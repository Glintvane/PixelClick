using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

internal sealed class Picker : Form {
    readonly CheckBox launch,auto;
    internal string Choice;
    internal bool Launch {get{return launch.Checked;}}
    internal bool AtLogin {get{return auto.Checked;}}
    internal Picker(bool update,string initial){
        Text="PixelClick 1.3";Font=SystemFonts.MessageBoxFont;
        AutoScaleMode=AutoScaleMode.Dpi;AutoSize=true;AutoSizeMode=AutoSizeMode.GrowAndShrink;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        var body=new FlowLayoutPanel {AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(16)};
        body.Controls.Add(new Label {Text=L.T("Выберите тему курсоров","Choose a pointer theme"),Font=new Font(Font.FontFamily,15,FontStyle.Bold),AutoSize=true});
        body.Controls.Add(new Label {AutoSize=true,Text=L.T("Установим все три темы и включим выбранную для вашей учётной записи.","All three themes will be installed. The selected one will be applied to your account.")});
        var row=new FlowLayoutPanel {AutoSize=true,WrapContents=false,Margin=new Padding(0,12,0,12)};
        foreach(string value in SchemeSwitch.Themes){
            var name=value;
            var preview=new Bitmap(180,66);
            using(var g=Graphics.FromImage(preview)){
                g.Clear(Color.FromArgb(33,38,57));
                int x=13;
                foreach(string r in new[]{"Arrow","Hand","Wait"}){
                    using(var s=Payload.Resource(name+r))
                    using(var b=Image.FromStream(s))g.DrawImageUnscaled(b,x,12);
                    x+=56;
                }
            }
            var item=new RadioButton {Text=L.SchemeName(name,L.Russian),AutoSize=true,Image=preview,
                TextImageRelation=TextImageRelation.ImageAboveText,CheckAlign=ContentAlignment.BottomLeft,
                TextAlign=ContentAlignment.BottomCenter,Padding=new Padding(2),Margin=new Padding(5)};
            item.CheckedChanged+=delegate{if(item.Checked)Choice=name;};
            row.Controls.Add(item);
            item.Checked=name==(initial??"Retro");
        }
        body.Controls.Add(row);
        launch=new CheckBox {AutoSize=true,Checked=true,Text=L.T("Запустить PixelClick сейчас","Start PixelClick now")};
        auto=new CheckBox {AutoSize=true,Checked=!update,Text=L.T("Запускать при входе в Windows","Start when I sign in to Windows")};
        body.Controls.Add(launch);
        if(update)body.Controls.Add(new Label{AutoSize=true,Text=L.T("Параметры автозапуска сохранятся.","Your startup preference will be kept.")});
        else body.Controls.Add(auto);
        body.Controls.Add(new Label {AutoSize=true,Margin=new Padding(3,10,3,4),Text=L.T("Дважды нажмите на варежку возле часов, чтобы вернуть прежние курсоры.","Double-click the tray mitten to restore your previous pointers.")});
        var buttons=new FlowLayoutPanel{AutoSize=true,WrapContents=false,Margin=new Padding(0,8,0,0)};
        var ok=new Button{AutoSize=true,Text=update?L.T("Обновить","Update"):L.T("Установить","Install"),DialogResult=DialogResult.OK};
        var cancel=new Button{AutoSize=true,Text=L.T("Отмена","Cancel"),DialogResult=DialogResult.Cancel};
        buttons.Controls.Add(ok);buttons.Controls.Add(cancel);
        body.Controls.Add(buttons);Controls.Add(body);AcceptButton=ok;CancelButton=cancel;
    }
}
