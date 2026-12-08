using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace RepairService
{
 public partial class EquipmentWindow : Window
 {
  public EquipmentWindow(){InitializeComponent();LoadData();}
  private void LoadData(){try{using(var db=new RepairServiceDBEntities()){string s=txtSearch==null?"":txtSearch.Text.Trim();IQueryable<Equipment> q=db.Equipment.Include("EquipmentTypes");if(s.Length>0)q=q.Where(x=>x.EquipmentName.Contains(s)||x.Model.Contains(s)||x.InventoryNumber.Contains(s)||x.SerialNumber.Contains(s));dgEquipment.ItemsSource=q.OrderBy(x=>x.EquipmentName).ToList();}}catch(Exception ex){MessageBox.Show("Ошибка загрузки: "+ex.GetBaseException().Message);}}
  private Equipment Selected(){return dgEquipment.SelectedItem as Equipment;}
  private void txtSearch_TextChanged(object s,TextChangedEventArgs e){if(IsLoaded)LoadData();}
  private void BtnAdd_Click(object s,RoutedEventArgs e){var w=new AddEquipmentWindow();if(w.ShowDialog()==true)LoadData();}
  private void BtnEdit_Click(object s,RoutedEventArgs e){var item=Selected();if(item==null){MessageBox.Show("Выберите оборудование.");return;}var w=new AddEquipmentWindow(item);if(w.ShowDialog()==true)LoadData();}
  private void BtnDelete_Click(object s,RoutedEventArgs e){var item=Selected();if(item==null){MessageBox.Show("Выберите оборудование.");return;}if(MessageBox.Show("Удалить выбранное оборудование? Если оно используется в заявках, удаление будет запрещено.","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;try{using(var db=new RepairServiceDBEntities()){var entity=db.Equipment.Find(item.EquipmentId);db.Equipment.Remove(entity);db.SaveChanges();}LoadData();}catch(Exception ex){MessageBox.Show("Нельзя удалить оборудование, связанное с заявками.\n"+ex.GetBaseException().Message);}}
 }
}
