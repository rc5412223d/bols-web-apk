using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace BolsDesktop;
static class Program {
 [STAThread] static void Main(){ ApplicationConfiguration.Initialize(); Application.Run(new MainForm()); }
}
class MainForm:Form {
 readonly Color bg=Color.FromArgb(10,13,25), panel=Color.FromArgb(20,26,44), mint=Color.FromArgb(111,231,218), white=Color.FromArgb(243,246,255);
 MainForm(){
  Text="無垠伺服器 Bols"; Width=980; Height=650; MinimumSize=new Size(800,540); BackColor=bg; ForeColor=white; Font=new Font("Segoe UI",10);
  var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Padding=new Padding(16)}; layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,230)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); Controls.Add(layout);
  var side=new Panel{Dock=DockStyle.Fill,BackColor=panel,Padding=new Padding(16)}; layout.Controls.Add(side,0,0);
  var logo=new Label{Text="B  無垠伺服器",Font=new Font("Segoe UI",18,FontStyle.Bold),ForeColor=mint,AutoSize=true};side.Controls.Add(logo);
  var subtitle=new Label{Text="COMMUNITY / MINECRAFT",ForeColor=Color.LightGray,AutoSize=true,Top=44};side.Controls.Add(subtitle);
  string[] items={"首頁","聊天室","公告","語音大廳","帳號"};
  int y=100; foreach(var item in items){var b=Button(item, y);side.Controls.Add(b);y+=54;}
  var main=new Panel{Dock=DockStyle.Fill,Padding=new Padding(30),BackColor=bg};layout.Controls.Add(main,1,0);
  var heading=new Label{Text="無垠伺服器",Font=new Font("Segoe UI",30,FontStyle.Bold),ForeColor=mint,AutoSize=true,Top=30};main.Controls.Add(heading);
  var desc=new Label{Text="Windows 桌面入口\n\n從這裡開啟伺服器網站與各項功能。",Font=new Font("Segoe UI",14),ForeColor=white,AutoSize=true,Top=100};main.Controls.Add(desc);
  var box=new Panel{Top=200,Width=650,Height=160,BackColor=panel};main.Controls.Add(box);
  var addr=new Label{Text="Minecraft Java Edition",ForeColor=mint,Font=new Font("Segoe UI",16,FontStyle.Bold),Left=24,Top=24,AutoSize=true};box.Controls.Add(addr);
  var ip=new Label{Text="bols.mysmp.cc",ForeColor=white,Font=new Font("Segoe UI",15),Left=24,Top=70,AutoSize=true};box.Controls.Add(ip);
  var copy=Button("複製伺服器 IP",110);copy.Left=24;copy.Top=110;copy.Width=180;copy.Click+=(s,e)=>{Clipboard.SetText("bols.mysmp.cc");MessageBox.Show("已複製 IP");};box.Controls.Add(copy);
  var web=Button("開啟 Bols 網站",390);web.Left=24;web.Top=210;web.Width=220;web.Click+=(s,e)=>Open("https://bols.dpdns.org/");main.Controls.Add(web);
  var footer=new Label{Text="桌面版初始版本 • 網站功能由官方網站提供",ForeColor=Color.Gray,AutoSize=true,Top=280};main.Controls.Add(footer);
 }
 Button Button(string text,int top){var b=new Button{Text=text,Left=12,Top=top,Width=190,Height=42,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(31,40,64),ForeColor=white};b.FlatAppearance.BorderColor=Color.FromArgb(48,59,88); b.Click+=(s,e)=>Open(text switch{"聊天室"=>"https://bols.dpdns.org/#chat","公告"=>"https://bols.dpdns.org/#announcements","語音大廳"=>"https://bols.dpdns.org/#voice","帳號"=>"https://bols.dpdns.org/#account",_=>"https://bols.dpdns.org/"});return b;}
 void Open(string url){try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}catch{MessageBox.Show("無法開啟連結");}}
}