using System;
using System.Linq;
using System.Windows;
namespace RepairService
{
 public partial class AddEquipmentWindow : Window
 {
  private readonly int? equipmentId;
  public AddEquipmentWindow() : this(null) { }
  public AddEquipmentWindow(Equipment item)
  {
   InitializeComponent();equipmentId=item==null?(int?)null:item.EquipmentId;
   using(var db=new RepairServiceDBEntities()){cmbType.ItemsSource=db.EquipmentTypes.OrderBy(x=>x.EquipmentTypeName).ToList();cmbType.DisplayMemberPath="EquipmentTypeName";cmbType.SelectedValuePath="EquipmentTypeId";}
   if(item!=null){txtTitle.Text="Редактирование оборудования";txtName.Text=item.EquipmentName;txtModel.Text=item.Model;txtSerial.Text=item.SerialNumber;txtInventory.Text=item.InventoryNumber;cmbType.SelectedValue=item.EquipmentTypeId;}
  }
  private void BtnSave_Click(object sender,RoutedEventArgs e)
  {
   if(string.IsNullOrWhiteSpace(txtName.Text)||cmbType.SelectedValue==null){MessageBox.Show("Укажите наименование и тип оборудования.");return;}
   try{using(var db=new RepairServiceDBEntities()){Equipment item=equipmentId.HasValue?db.Equipment.Find(equipmentId.Value):new Equipment();if(item==null){MessageBox.Show("Оборудование не найдено.");return;}item.EquipmentName=txtName.Text.Trim();item.Model=txtModel.Text.Trim();item.SerialNumber=txtSerial.Text.Trim();item.InventoryNumber=txtInventory.Text.Trim();item.EquipmentTypeId=Convert.ToInt32(cmbType.SelectedValue);if(!equipmentId.HasValue)db.Equipment.Add(item);db.SaveChanges();}
   DialogResult=true;Close();}catch(Exception ex){MessageBox.Show("Ошибка сохранения: "+ex.GetBaseException().Message);}
  }
 }
}
