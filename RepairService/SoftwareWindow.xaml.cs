using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace RepairService
{
 public partial class SoftwareWindow : Window
 {
  public SoftwareWindow(){InitializeComponent();LoadData();}
  private void LoadData(){try{using(var db=new RepairServiceDBEntities()){string s=txtSearch==null?"":txtSearch.Text.Trim();var q=db.Software.AsQueryable();if(s.Length>0)q=q.Where(x=>x.SoftwareName.Contains(s)||x.Version.Contains(s)||x.LicenseType.Contains(s));dgSoftware.ItemsSource=q.OrderBy(x=>x.SoftwareName).ToList();}}catch(Exception ex){MessageBox.Show("Ошибка загрузки: "+ex.GetBaseException().Message);}}
  private Software Selected(){return dgSoftware.SelectedItem as Software;}
  private void txtSearch_TextChanged(object s,TextChangedEventArgs e){if(IsLoaded)LoadData();}
  private void BtnAdd_Click(object s,RoutedEventArgs e){var w=new AddSoftwareWindow();if(w.ShowDialog()==true)LoadData();}
  private void BtnEdit_Click(object s,RoutedEventArgs e){var item=Selected();if(item==null){MessageBox.Show("Выберите программу.");return;}var w=new AddSoftwareWindow(item);if(w.ShowDialog()==true)LoadData();}
  private void BtnDelete_Click(object s,RoutedEventArgs e){var item=Selected();if(item==null){MessageBox.Show("Выберите программу.");return;}if(MessageBox.Show("Удалить выбранную запись? Если ПО используется в заявках, удаление будет запрещено.","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;try{using(var db=new RepairServiceDBEntities()){var entity=db.Software.Find(item.SoftwareId);db.Software.Remove(entity);db.SaveChanges();}LoadData();}catch(Exception ex){MessageBox.Show("Нельзя удалить ПО, связанное с заявками.\n"+ex.GetBaseException().Message);}}
 }
}
