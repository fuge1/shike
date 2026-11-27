using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;
class Setup {
 static string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MinuteMarkOffline");
 static string[] Files={"index.html","style.css","app.js","icon.ico","studio.js"};
 static string DesktopLink=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"时刻图片水印.lnk");
 static string Menu=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"时刻图片水印");
 static void Link(string path,string args){Type t=Type.GetTypeFromProgID("WScript.Shell");dynamic shell=Activator.CreateInstance(t);dynamic link=shell.CreateShortcut(path);link.TargetPath=Path.Combine(Root,"MinuteMark.exe");link.IconLocation=Path.Combine(Root,"icon.ico");link.Arguments=args;link.WorkingDirectory=Root;link.Description="离线批量图片时间地点水印";link.Save();}
 [STAThread] static void Main(string[] args){Application.EnableVisualStyles();try{
 if(args.Length>0&&args[0]=="/run"){Launch();return;}
 if(args.Length>0&&args[0]=="/uninstall"){
 if(MessageBox.Show("卸载时刻图片水印？原始图片和导出文件会保留。","卸载",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 foreach(string f in Files){string p=Path.Combine(Root,f);if(File.Exists(p))File.Delete(p);}if(File.Exists(DesktopLink))File.Delete(DesktopLink);
 foreach(string f in new[]{"时刻图片水印.lnk","卸载.lnk"}){string p=Path.Combine(Menu,f);if(File.Exists(p))File.Delete(p);}if(Directory.Exists(Menu)&&Directory.GetFileSystemEntries(Menu).Length==0)Directory.Delete(Menu);
 Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\MinuteMarkOffline",false);
 string bat=Path.Combine(Path.GetTempPath(),"MinuteMark-remove-"+Guid.NewGuid().ToString("N")+".cmd");
 File.WriteAllText(bat,"@echo off\r\nping 127.0.0.1 -n 3 >nul\r\ndel /q \""+Path.Combine(Root,"MinuteMark.exe")+"\"\r\nrd \""+Root+"\" 2>nul\r\ndel \"%~f0\"\r\n",System.Text.Encoding.Default);
 Process.Start(new ProcessStartInfo("cmd.exe","/c \""+bat+"\""){CreateNoWindow=true,UseShellExecute=false});return;}
 if(MessageBox.Show("安装时刻图片水印 V1.8？\n\n安装到："+Root+"\n无需管理员权限。安装后完全离线使用，通过本机浏览器运行。","时刻 · 离线安装",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return;
 Directory.CreateDirectory(Root);foreach(string f in Files){using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(f))using(FileStream d=File.Create(Path.Combine(Root,f)))s.CopyTo(d);}
 string exe=Path.Combine(Root,"MinuteMark.exe");if(!String.Equals(Application.ExecutablePath,exe,StringComparison.OrdinalIgnoreCase))File.Copy(Application.ExecutablePath,exe,true);
 Directory.CreateDirectory(Menu);Link(DesktopLink,"/run");Link(Path.Combine(Menu,"时刻图片水印.lnk"),"/run");Link(Path.Combine(Menu,"卸载.lnk"),"/uninstall");
 using(RegistryKey k=Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\MinuteMarkOffline")){k.SetValue("DisplayName","时刻图片水印（离线版）");k.SetValue("DisplayVersion","1.8.0");k.SetValue("DisplayIcon",exe);k.SetValue("Publisher","Minute Mark");k.SetValue("InstallLocation",Root);k.SetValue("UninstallString","\""+exe+"\" /uninstall");k.SetValue("NoModify",1);k.SetValue("NoRepair",1);}
 if(MessageBox.Show("安装完成，桌面快捷方式已创建。现在打开？","安装完成",MessageBoxButtons.YesNo)==DialogResult.Yes)Launch();
 }catch(Exception e){MessageBox.Show(e.Message,"操作未完成",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
 static void Launch(){string html=Path.Combine(Root,"index.html");string[] candidates={Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),@"Microsoft\Edge\Application\msedge.exe"),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"Microsoft\Edge\Application\msedge.exe")};foreach(string edge in candidates)if(File.Exists(edge)){Process.Start(edge,"--app=\""+new Uri(html).AbsoluteUri+"\"");return;}Process.Start(new ProcessStartInfo(html){UseShellExecute=true});}
}





