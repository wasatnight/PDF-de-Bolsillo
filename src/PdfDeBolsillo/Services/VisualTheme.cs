using System.Windows;
using System.Windows.Media;
using System.Runtime.InteropServices;
using System.Windows.Interop;
namespace PdfDeBolsillo.Services;
public static class VisualTheme
{
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref int value,int size);
 public static void UpdateCaption(Window window)
 {
  if(SystemParameters.HighContrast)return;
  var handle=new WindowInteropHelper(window).Handle;if(handle==IntPtr.Zero)return;
  int dark=IsLight?0:1;DwmSetWindowAttribute(handle,20,ref dark,4);
  int background=IsLight?0x00FFF6FB:0x002F2328;DwmSetWindowAttribute(handle,35,ref background,4);
  int text=IsLight?0x002E1B26:0x00FFF2FC;DwmSetWindowAttribute(handle,36,ref text,4);
 }
 public static bool IsLight {get;private set;}
 public static void Apply(bool light)
 {
  IsLight=light;
  var tokens=new (string Key,string Dark,string Light)[]{
   ("Canvas","#0B0A0E","#F3EDF7"),("Ink","#FCF2FF","#261B2E"),("MutedInk","#E0D4E8","#5D486B"),
   ("Line","#2BE5CEFF","#3A5E3F71"),("GlassEdge","#3AE5CEFF","#55B89AC9"),
   ("ShellBase","#DD2D2736","#DCFFF9FF"),("Field","#C917141D","#DCFFFBFF"),
   ("Raised","#18ECE0FF","#B0FFFFFF"),("Hover","#2CF995D2","#228A286F"),
   ("Selected","#70533448","#EAEAD2E5"),("Accent","#F995D2","#8A286F"),
   ("AccentInk","#260F30","#FFF3FC"),("AccentEnd","#F09BD9","#782461"),
   ("ErrorInk","#FFB1CE","#A3224E"),("Popover","#FF211C29","#FFFFF9FF"),
   ("Overlay","#AD0B0910","#8050425A"),("RoseLight","#68623869","#44D3A7D8"),
   ("VioletLight","#665D4279","#55BFA4D9"),("Highlight","#15F3DCFF","#A0FFFFFF")};
  foreach(var (key,dark,day) in tokens){
   Color color=(Color)ColorConverter.ConvertFromString(light?day:dark);
   if(SystemParameters.HighContrast)
    color=key is "Ink" or "MutedInk" or "ErrorInk"?SystemColors.WindowTextColor:
     key is "Accent" or "Selected"?SystemColors.HighlightColor:
     key is "AccentInk"?SystemColors.HighlightTextColor:
     key is "Line" or "GlassEdge"?SystemColors.WindowTextColor:SystemColors.WindowColor;
   Application.Current.Resources[key+"Color"]=color;
   var brush=new SolidColorBrush(color);brush.Freeze();Application.Current.Resources[key]=brush;
  }
  foreach(Window window in Application.Current.Windows)UpdateCaption(window);
 }
}
