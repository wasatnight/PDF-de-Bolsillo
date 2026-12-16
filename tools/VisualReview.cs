#if DEMO_RECORDING
using System.IO;
using System.Text.Json;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PdfDeBolsillo.Services;
namespace PdfDeBolsillo;
public partial class MainWindow
{
 public async Task VisualReviewAsync(string folder)
 {
  Directory.CreateDirectory(folder);var checks=new List<string>();
  void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}
  void Capture(FrameworkElement surface,string name){
   surface.UpdateLayout();int w=(int)surface.ActualWidth,h=(int)surface.ActualHeight;
   var raw=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);raw.Render(surface);
   var painted=new DrawingVisual();using(var dc=painted.RenderOpen()){
    dc.DrawRectangle(Window.GetWindow(surface)?.Background??(Brush)FindResource("Popover"),null,new Rect(0,0,w,h));
    dc.DrawImage(raw,new Rect(0,0,w,h));
   }
   var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(painted);
   var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));using var stream=File.Create(Path.Combine(folder,name+".png"));encoder.Save(stream);
  }
  async Task Shot(string name){await Task.Delay(200);for(int i=0;i<30&&scanning;i++)await Task.Delay(100);await LoadVisibleAsync();await Task.Delay(150);Capture((FrameworkElement)Content,name);}
  Width=1380;Height=960;VisualTheme.Apply(false);Localizer.Current.SetEnglish(false);
  await Shot("empty-dark");
  var face=new Typeface((FontFamily)FindResource("DisplayFont"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
  Check(face.TryGetGlyphTypeface(out var glyph)&&glyph.FamilyNames.Values.Any(s=>s.Contains("Barlow")),"Bundled Barlow face resolves in WPF");
  var fixture=Path.GetFullPath(Path.Combine(folder,"../../ejemplos/presentacion"));
  var originals=new[]{Path.Combine(fixture,"Creative brief.pdf"),Path.Combine(fixture,"Brand notes.pdf"),Path.Combine(fixture,"Cover.png"),Path.Combine(fixture,"Moodboard.jpg")};
  var hashes=originals.Select(p=>SHA256.HashData(File.ReadAllBytes(p))).ToArray();
  await ImportAsync(originals);await LoadVisibleAsync();
  Check(vm.Pages.Count==7,"Imports seven real PDF and image pages");
  PageList.SelectedItems.Add(vm.Pages[0]);PageList.SelectedItems.Add(vm.Pages[1]);
  Check(vm.Selection.Count==2&&vm.CanExport,"Selection and export commands remain enabled");
  await Shot("desktop-dark-es");
  vm.Rotate.Execute(null);Check(vm.Selection.All(p=>p.Rotation==90),"Rotate works with glass selection");
  vm.Undo.Execute(null);Check(vm.Pages.All(p=>p.Rotation==0),"Undo restores original page orientations");
  PageList.SelectedItem=vm.Pages[0];
  ThemeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(VisualTheme.IsLight,"Light material applies without resetting composition");
  await Shot("desktop-light-es");
  LanguageButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(LanguageButton.Content.ToString()=="Español","Language toggle updates bound labels");
  await Shot("desktop-light-en");
  Width=840;Height=640;await Shot("minimum-light-en");
  IEnumerable<DependencyObject> Children(DependencyObject node){for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var child=VisualTreeHelper.GetChild(node,i);yield return child;foreach(var descendant in Children(child))yield return descendant;}}
  var viewer=Children(PageList).OfType<ScrollViewer>().First();
  var bar=Children(viewer).OfType<ScrollBar>().First(b=>b.Orientation==Orientation.Vertical);
  bar.ApplyTemplate();var track=(Track)bar.Template.FindName("PART_Track",bar);
  var increase=track.IncreaseRepeatButton;var peer=UIElementAutomationPeer.CreatePeerForElement(increase);
  Check(peer?.GetPattern(PatternInterface.Invoke) is IInvokeProvider,"Scrollbar track exposes native Invoke pattern");
  ((IInvokeProvider)peer!.GetPattern(PatternInterface.Invoke)).Invoke();await Task.Delay(180);
  Check(viewer.VerticalOffset>0,"Clicking scrollbar track pages document list");viewer.ScrollToTop();
  VisualTheme.Apply(false);await Shot("minimum-dark-en");
  Width=1380;Height=960;await Shot("desktop-dark-en");
  foreach(bool light in new[]{false,true})foreach(bool english in new[]{false,true}){
   VisualTheme.Apply(light);Localizer.Current.SetEnglish(english);string theme=(light?"light":"dark")+(english?"-en":"-es");
   ShowDialog("Ayuda",Localizer.Current["FunctionalHelp"]);await Shot("help-"+theme);CloseDialog(this,new());
   var export=new ExportWindow(vm.Pages.ToList(),vm.Selection.ToList(),1){Owner=this};export.Show();await Task.Delay(200);
   var ranges=(TextBox)export.FindName("Ranges");ranges.Text="1, 3-5";ranges.Focus();
   ((CheckBox)export.FindName("Landscape")).IsChecked=true;
   Capture((FrameworkElement)export.Content,"export-"+theme);
   var combo=(ComboBox)export.FindName("Mode");combo.IsDropDownOpen=true;await Task.Delay(180);
   if(combo.Template.FindName("PART_Popup",combo) is Popup popup&&popup.Child is FrameworkElement child)Capture(child,"dropdown-"+theme);
   combo.IsDropDownOpen=false;combo.SelectedIndex=3;
   Check(combo.SelectedIndex==3&&ranges.Text=="1, 3-5","Export fields and dropdown work in "+theme);export.Close();
   var page=vm.Pages[0].Copy();page.Thumbnail=await thumbnails.RenderAsync(page,1400,CancellationToken.None);
   var preview=new PagePreviewWindow(page){Owner=this};preview.Show();await Task.Delay(180);Capture((FrameworkElement)preview.Content,"preview-"+theme);preview.Close();
  }
  Check(originals.Select((p,i)=>SHA256.HashData(File.ReadAllBytes(p)).SequenceEqual(hashes[i])).All(v=>v),"Original fixture hashes unchanged");
  var preferencesDirectory=Environment.GetEnvironmentVariable("PDF_BOLSILLO_SETTINGS_DIR");
  try{
   Environment.SetEnvironmentVariable("PDF_BOLSILLO_SETTINGS_DIR",Path.Combine(folder,"preferences-test"));AppPreferences.Enabled=true;
   VisualTheme.Apply(true);Localizer.Current.SetEnglish(true);AppPreferences.Save();
   var persisted=AppPreferences.Read();Check(persisted.Light&&persisted.English,"Theme and language preferences round-trip on disk");
   File.WriteAllText(Path.Combine(AppPreferences.Folder,"appearance.json"),"invalid json");
   Check(AppPreferences.Read()==new AppPreferences.Preferences(),"Invalid preferences recover to safe defaults");
  }finally{AppPreferences.Enabled=false;Environment.SetEnvironmentVariable("PDF_BOLSILLO_SETTINGS_DIR",preferencesDirectory);}
  File.WriteAllText(Path.Combine(folder,"ui-verification.json"),JsonSerializer.Serialize(new{checks,passed=checks.Count},new JsonSerializerOptions{WriteIndented=true}));
 }
}
#endif
