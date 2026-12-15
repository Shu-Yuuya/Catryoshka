using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
[assembly:AssemblyTitle("Catryoshka")]
[assembly:AssemblyProduct("猫里有猫 · ねこリョーシカ")]
[assembly:AssemblyVersion("1.0.0.0")]
class Neko {
 [STAThread] static int Main(string[] args){
 bool test=Array.IndexOf(args,"--self-test")>=0;
 string work=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"tmp");
 try{
 string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
 string home=Path.Combine(test?work:local,"CatryoshkaGame");
 Directory.CreateDirectory(home);
 string path=Path.Combine(home,"game.html");
 string temp=Path.Combine(home,Guid.NewGuid().ToString("N")+".tmp");
 using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("game.html"))
 using(var output=File.Create(temp)){input.CopyTo(output);}
 if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
 string url=new Uri(path).AbsoluteUri;
 if(test){File.WriteAllText(Path.Combine(work,"NekoLaunch.txt"),url);return 0;}
 foreach(string name in new[]{@"Microsoft\Edge\Application\msedge.exe",@"Google\Chrome\Application\chrome.exe"})
 foreach(string dir in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),local}){
 string exe=Path.Combine(dir,name);
 if(!File.Exists(exe))continue;
 var info=new ProcessStartInfo(exe);
 info.UseShellExecute=false;
 info.Arguments="--app=\""+url+"\" --window-size=1080,820";
 try{
 using(var proc=Process.Start(info)){return 0;}
 }catch(System.ComponentModel.Win32Exception){continue;}
 }

 Process.Start(new ProcessStartInfo(path){UseShellExecute=true});return 0;
 }catch(Exception e){
 if(test)File.WriteAllText(Path.Combine(work,"NekoLaunch.txt"),e.ToString());
 else MessageBox.Show("启动失败，请检查浏览器及文件权限。\n起動できません。ブラウザーとファイルのアクセス権をご確認ください。\n"+e.Message,"Catryoshka");
 return 1;
 }
 }
}
