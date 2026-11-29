using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Drawing;
using System.Windows.Forms;

namespace BolsDesktop;
static class Program { [STAThread] static void Main(){ApplicationConfiguration.Initialize();Application.Run(new MainForm());}}
class MainForm:Form {
 const string Api="https://auth.bols.dpdns.org";
 readonly HttpClient http=new(); string session="", channel="server";
 Color bg=Color.FromArgb(10,13,25), panel=Color.FromArgb(20,26,44), mint=Color.FromArgb(111,231,218), fg=Color.FromArgb(243,246,255);
 Label status, messages; TextBox email,password,composer; ComboBox channels; Button send,loginBtn;
 MainForm(){
 Text="無垠伺服器 Bols";Width=1050;Height=720;MinimumSize=new Size(800,600);BackColor=bg;ForeColor=fg;Font=new Font("Segoe UI",10);
 var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Padding=new Padding(12)};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,230));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Controls.Add(layout);
 var side=new Panel{Dock=DockStyle.Fill,BackColor=panel,Padding=new Padding(12)};layout.Controls.Add(side,0,0);
 var logo=new Label{Text="B  無垠伺服器",Font=new Font("Segoe UI",18,FontStyle.Bold),ForeColor=mint,AutoSize=true,Top=10};side.Controls.Add(logo);
 status=new Label{Text="尚未登入",Top=58,AutoSize=true,ForeColor=Color.LightGray};side.Controls.Add(status);
 email=new TextBox{PlaceholderText="Email",Top=95,Width=190};side.Controls.Add(email);
 password=new TextBox{PlaceholderText="密碼",Top=135,Width=190,UseSystemPasswordChar=true};side.Controls.Add(password);
 loginBtn=new Button{Text="登入",Top=180,Width=190,Height=38};loginBtn.Click+=async(_,_)=>await Login();side.Controls.Add(loginBtn);
 var openWeb=new Button{Text="Google 登入 / 網站",Top=230,Width=190,Height=38};openWeb.Click+=(_,_)=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://bols.dpdns.org/"){UseShellExecute=true});side.Controls.Add(openWeb);
 var ip=new Label{Text="伺服器 IP\nbols.mysmp.cc",Top=300,AutoSize=true,ForeColor=mint};side.Controls.Add(ip);
 var main=new Panel{Dock=DockStyle.Fill,BackColor=bg,Padding=new Padding(16)};layout.Controls.Add(main,1,0);
 var title=new Label{Text="聊天室",Top=5,Font=new Font("Segoe UI",24,FontStyle.Bold),ForeColor=mint,AutoSize=true};main.Controls.Add(title);
 channels=new ComboBox{Top=60,Left=0,Width=220,DropDownStyle=ComboBoxStyle.DropDownList};channels.Items.AddRange(new object[]{"伺服器聊天","Litematica","公告"});channels.SelectedIndex=0;channels.SelectedIndexChanged+=async(_,_)=>{channel=channels.SelectedIndex==0?"server":channels.SelectedIndex==1?"litematica":"announcement";await LoadChat();};main.Controls.Add(channels);
 messages=new Label{Top=105,Left=0,Width=730,Height=430,AutoSize=false,BackColor=panel,ForeColor=fg,Padding=new Padding(12),Font=new Font("Segoe UI",10),};main.Controls.Add(messages);
 composer=new TextBox{Top=550,Left=0,Width=600,Height=36};main.Controls.Add(composer);
 send=new Button{Text="送出",Top=548,Left=610,Width=110,Height=40};send.Click+=async(_,_)=>await Send();main.Controls.Add(send);
 var refresh=new Button{Text="重新整理",Top=60,Left=240,Width=130};refresh.Click+=async(_,_)=>await LoadChat();main.Controls.Add(refresh);
 }
 async Task Login(){try{loginBtn.Enabled=false;var body=JsonSerializer.Serialize(new{email=email.Text,password=password.Text});var r=await http.PostAsync(Api+"/api/auth/login",new StringContent(body,Encoding.UTF8,"application/json"));var txt=await r.Content.ReadAsStringAsync();using var d=JsonDocument.Parse(txt);if(!r.IsSuccessStatusCode){MessageBox.Show(d.RootElement.TryGetProperty("error",out var e)?e.GetString():"登入失敗");return;}session=d.RootElement.GetProperty("session").GetString()??"";status.Text="已登入";await LoadChat();}catch(Exception ex){MessageBox.Show("登入錯誤："+ex.Message);}finally{loginBtn.Enabled=true;}}
 async Task LoadChat(){if(string.IsNullOrEmpty(session)){messages.Text="請先登入以讀取聊天紀錄。";return;}try{var req=new HttpRequestMessage(HttpMethod.Get,Api+"/api/chat?channel="+channel);req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",session);var r=await http.SendAsync(req);var txt=await r.Content.ReadAsStringAsync();if(!r.IsSuccessStatusCode){messages.Text=txt;return;}using var d=JsonDocument.Parse(txt);var arr=d.RootElement.ValueKind==JsonValueKind.Array?d.RootElement:d.RootElement.TryGetProperty("messages",out var m)?m:d.RootElement;var sb=new StringBuilder();if(arr.ValueKind==JsonValueKind.Array){foreach(var item in arr.EnumerateArray()){var name=item.TryGetProperty("user",out var u)&&u.TryGetProperty("name",out var n)?n.GetString():"玩家";var msg=item.TryGetProperty("text",out var t)?t.GetString():"";sb.AppendLine($"[{name}] {msg}");}}messages.Text=sb.Length==0?"尚無訊息":sb.ToString();}catch(Exception ex){messages.Text="載入失敗："+ex.Message;}}
 async Task Send(){if(string.IsNullOrWhiteSpace(composer.Text)||session=="")return;try{var req=new HttpRequestMessage(HttpMethod.Post,Api+"/api/chat");req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",session);req.Content=new StringContent(JsonSerializer.Serialize(new{text=composer.Text,channel=channel}),Encoding.UTF8,"application/json");var r=await http.SendAsync(req);if(r.IsSuccessStatusCode){composer.Clear();await LoadChat();}else MessageBox.Show(await r.Content.ReadAsStringAsync());}catch(Exception ex){MessageBox.Show(ex.Message);}}
}