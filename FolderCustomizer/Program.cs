//レジストリキー：コンピューター\HKEY_CLASSES_ROOT\Directory\shell\EditFolderComment
//コマンド(コメント設定)："FolderCustomizer.exe" "%1" c
//コマンド(アイコン設定)："FolderCustomizer.exe" "%1" i

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using IniParser;
using IniParser.Model;

namespace FolderCustomizer
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2) //モード指定なし
                return;

            string mode = args[1].ToLower();

            try
            {
                string folder_path = args[0];
                string ini_path = folder_path + "\\desktop.ini";
                var parser = new FileIniDataParser();
                IniData ini;

                //desktop.iniの読み込み
                if (File.Exists(ini_path))
                {
                    using (var sr = new StreamReader(ini_path, Encoding.GetEncoding("Shift_JIS")))
                    {
                        ini = parser.ReadData(sr);
                    }
                }
                else
                {
                    ini = new IniData();
                }

                //フォルダ設定
                if (mode == "c") // コメント設定
                {
                    string[] items = new string[] { "" };
                    var path = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "/CommentHistory.txt";
                    if (File.Exists(path))
                    {
                        using (var sr = new StreamReader(path, Encoding.GetEncoding("Shift_JIS")))
                        {
                            items = sr.ReadToEnd().Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                        }
                    }
                    List<string> item_list = items.ToList();
                    item_list.Sort();

                    var dialog = new CommentDialog();
                    dialog.ComboBoxItems = item_list.ToArray();
                    dialog.ComboBoxText = ini[".ShellClassInfo"]["InfoTip"];
                    var result = dialog.ShowDialog();
                    if (result != System.Windows.Forms.DialogResult.OK)
                        return;
                    var comment = dialog.GetInputText();
                    ini[".ShellClassInfo"]["InfoTip"] = comment;

                    if (!string.IsNullOrWhiteSpace(comment))
                    {
                        if (item_list.Contains(comment))
                        {
                            item_list.Remove(comment);
                            item_list.Insert(0, comment);
                        }
                        else
                        {
                            item_list.Insert(0, comment);
                            int max_comment = 30; //コメントの記憶数上限
                            if (item_list.Count > max_comment)
                                item_list.RemoveRange(max_comment, item_list.Count - max_comment);
                        }
                    }
                    using (var sw = new StreamWriter(path, false, Encoding.GetEncoding("Shift_JIS")))
                    {
                        sw.Write(string.Join("\r\n", item_list));
                    }
                }
                else if (mode == "i") // アイコン設定
                {
                    var dialog = new IconDialog();
                    var result = dialog.ShowDialog();
                    if (result != System.Windows.Forms.DialogResult.OK)
                        return;
                    ini[".ShellClassInfo"]["IconResource"] = dialog.GetIconPath();
                }
                else
                {
                    return;
                }

                //desktop.iniへの書き込み
                if (File.Exists(ini_path))
                    File.SetAttributes(ini_path, FileAttributes.Normal);
                using (var sw = new StreamWriter(ini_path, false, Encoding.GetEncoding("Shift_JIS")))
                {
                    parser.WriteData(sw, ini);
                }
                File.SetAttributes(ini_path, FileAttributes.Hidden | FileAttributes.System);
                File.SetAttributes(folder_path, FileAttributes.System);

                //desktop.iniの即時反映
                Win32Api.SetFolderCustomSettings(folder_path);
            }
            catch (Exception ex)
            {
                Console.WriteLine("<---------- Error message ---------->");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            //Console.Write("\nPress <Enter> to exit... ");
            //while (Console.ReadKey().Key != ConsoleKey.Enter) { }
        }
    }
}
