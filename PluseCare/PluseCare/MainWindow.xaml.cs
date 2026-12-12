using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using PluseCare.Models;
using PluseCare.Services;
namespace PluseCare;
public partial class MainWindow : Window {
 readonly ScannerService scanner=new(); readonly CleanupService cleaner=new();
 readonly ObservableCollection<ScanItem> items=new();
 public MainWindow(){InitializeComponent();ResultsGrid.ItemsSource=items;}
 async void Scan_Click(object sender,RoutedEventArgs e) {
  StatusText.Text="Scanning user folders. This may take a while…"; items.Clear();
  ItemsCount.Text="…"; SpaceCount.Text="…";
  var roots=new[]{Path.GetTempPath(),Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}.Distinct().ToArray();
  try {
   var progress=new Progress<string>(s=>StatusText.Text=s);
   var found=await scanner.ScanAsync(roots,progress,CancellationToken.None);
   foreach(var x in found) items.Add(x);
   ItemsCount.Text=items.Count.ToString("N0"); SpaceCount.Text=Format(items.Sum(x=>x.SizeBytes));
   StatusText.Text=$"Scan complete — {items.Count:N0} results. Review before cleaning.";
  } catch(Exception ex){StatusText.Text="Scan failed: "+ex.Message;}
 }
 void Clean_Click(object sender,RoutedEventArgs e) {
  var chosen=items.Where(x=>x.IsSelected).ToList();
  if(chosen.Count==0){MessageBox.Show("Select files to clean first.");return;}
  if(MessageBox.Show($"Move {chosen.Count} selected file(s) to the Windows Recycle Bin?","Confirm cleanup",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;
  int moved=cleaner.MoveToRecycleBin(chosen);
  foreach(var x in chosen.Where(x=>!File.Exists(x.FullPath)).ToList())items.Remove(x);
  ItemsCount.Text=items.Count.ToString("N0"); SpaceCount.Text=Format(items.Sum(x=>x.SizeBytes));
  StatusText.Text=$"Moved {moved} file(s) to the Recycle Bin.";
 }
 void SelectNone_Click(object sender,RoutedEventArgs e){foreach(var x in items)x.IsSelected=false;ResultsGrid.Items.Refresh();}
 static string Format(long b){string[] u={"B","KB","MB","GB","TB"};double n=b;int i=0;while(n>=1024&&i<u.Length-1){n/=1024;i++;}return $"{n:N1} {u[i]}";}
}
