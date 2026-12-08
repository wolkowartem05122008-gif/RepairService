using System;
using System.Windows;
namespace RepairService
{
 public partial class AddSoftwareWindow : Window
 {
  private readonly int? softwareId;
  public AddSoftwareWindow() : this(null) { }
  public AddSoftwareWindow(Software item){InitializeComponent();softwareId=item==null?(int?)null:item.SoftwareId;if(item!=null){txtTitle.Text="Редактирование ПО";txtName.Text=item.SoftwareName;txtVersion.Text=item.Version;txtLicense.Text=item.LicenseType;}}
  private void BtnSave_Click(object sender,RoutedEventArgs e){if(string.IsNullOrWhiteSpace(txtName.Text)){MessageBox.Show("Введите название программного продукта.");return;}try{using(var db=new RepairServiceDBEntities()){var item=softwareId.HasValue?db.Software.Find(softwareId.Value):new Software();if(item==null){MessageBox.Show("Запись не найдена.");return;}item.SoftwareName=txtName.Text.Trim();item.Version=txtVersion.Text.Trim();item.LicenseType=txtLicense.Text.Trim();if(!softwareId.HasValue)db.Software.Add(item);db.SaveChanges();}DialogResult=true;Close();}catch(Exception ex){MessageBox.Show("Ошибка сохранения: "+ex.GetBaseException().Message);}}
 }
}
