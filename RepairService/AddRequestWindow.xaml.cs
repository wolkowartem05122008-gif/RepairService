using System;
using System.Linq;
using System.Windows;

namespace RepairService
{
 public partial class AddRequestWindow : Window
 {
  private readonly Users currentUser;
  public AddRequestWindow() : this(null) { }
  public AddRequestWindow(Users user)
  {
   InitializeComponent();currentUser=user;
   try{using(var db=new RepairServiceDBEntities())
   {
    cmbEquipment.ItemsSource=db.Equipment.OrderBy(x=>x.EquipmentName).ToList();cmbEquipment.DisplayMemberPath="EquipmentName";cmbEquipment.SelectedValuePath="EquipmentId";
    cmbSoftware.ItemsSource=db.Software.OrderBy(x=>x.SoftwareName).ToList();cmbSoftware.DisplayMemberPath="SoftwareName";cmbSoftware.SelectedValuePath="SoftwareId";
    cmbStatus.ItemsSource=db.Statuses.OrderBy(x=>x.StatusId).ToList();cmbStatus.DisplayMemberPath="StatusName";cmbStatus.SelectedValuePath="StatusId";
    cmbSpecialist.ItemsSource=db.Users.Where(x=>x.RoleId==3).OrderBy(x=>x.LastName).ToList();cmbSpecialist.DisplayMemberPath="LastName";cmbSpecialist.SelectedValuePath="UserId";
   }
   if(cmbStatus.Items.Count>0)cmbStatus.SelectedValue=1;
   if(cmbSpecialist.Items.Count>0)cmbSpecialist.SelectedIndex=0;
   }
   catch(Exception ex){MessageBox.Show("Не удалось загрузить справочники: "+ex.GetBaseException().Message);}
  }
  private void BtnSave_Click(object sender,RoutedEventArgs e)
  {
   if(string.IsNullOrWhiteSpace(txtProblem.Text)||cmbEquipment.SelectedValue==null||cmbStatus.SelectedValue==null||cmbSpecialist.SelectedValue==null)
   {MessageBox.Show("Заполните описание и выберите оборудование, статус и специалиста.","Проверка данных",MessageBoxButton.OK,MessageBoxImage.Warning);return;}
   try{using(var db=new RepairServiceDBEntities())
   {
    var request=new Requests{RequestDate=DateTime.Now,ProblemDescription=txtProblem.Text.Trim(),UserId=currentUser==null?1:currentUser.UserId,EquipmentId=Convert.ToInt32(cmbEquipment.SelectedValue),SoftwareId=cmbSoftware.SelectedValue==null?(int?)null:Convert.ToInt32(cmbSoftware.SelectedValue),SpecialistId=Convert.ToInt32(cmbSpecialist.SelectedValue),StatusId=Convert.ToInt32(cmbStatus.SelectedValue)};
    db.Requests.Add(request);db.SaveChanges();
    var status=db.Statuses.Find(request.StatusId);db.WorkHistory.Add(new WorkHistory{RequestId=request.RequestId,ChangeDate=DateTime.Now,OldStatus="—",NewStatus=status==null?"Новая":status.StatusName,Comment="Заявка зарегистрирована"});db.SaveChanges();
   }
   MessageBox.Show("Заявка успешно зарегистрирована.","Готово",MessageBoxButton.OK,MessageBoxImage.Information);DialogResult=true;Close();}
   catch(Exception ex){MessageBox.Show("Не удалось сохранить заявку: "+ex.GetBaseException().Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}
  }
 }
}
