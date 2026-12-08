using System;
using System.Linq;
using System.Windows;

namespace RepairService
{
 public partial class EditRequestWindow : Window
 {
  private readonly int requestId; private readonly Users currentUser;
  public EditRequestWindow(Requests request) : this(request,null) { }
  public EditRequestWindow(Requests request,Users user)
  {
   InitializeComponent();requestId=request.RequestId;currentUser=user;txtHeading.Text="Заявка №"+requestId;
   try{using(var db=new RepairServiceDBEntities())
   {
    cmbStatus.ItemsSource=db.Statuses.OrderBy(x=>x.StatusId).ToList();cmbStatus.DisplayMemberPath="StatusName";cmbStatus.SelectedValuePath="StatusId";
    cmbEquipment.ItemsSource=db.Equipment.OrderBy(x=>x.EquipmentName).ToList();cmbEquipment.DisplayMemberPath="EquipmentName";cmbEquipment.SelectedValuePath="EquipmentId";
    cmbSoftware.ItemsSource=db.Software.OrderBy(x=>x.SoftwareName).ToList();cmbSoftware.DisplayMemberPath="SoftwareName";cmbSoftware.SelectedValuePath="SoftwareId";
    cmbSpecialist.ItemsSource=db.Users.Where(x=>x.RoleId==3).OrderBy(x=>x.LastName).ToList();cmbSpecialist.DisplayMemberPath="LastName";cmbSpecialist.SelectedValuePath="UserId";
    var fresh=db.Requests.Find(requestId);if(fresh==null){MessageBox.Show("Заявка не найдена.");Close();return;}
    txtProblem.Text=fresh.ProblemDescription;cmbStatus.SelectedValue=fresh.StatusId;cmbEquipment.SelectedValue=fresh.EquipmentId;cmbSoftware.SelectedValue=fresh.SoftwareId;cmbSpecialist.SelectedValue=fresh.SpecialistId;
    if(user!=null && user.RoleId==3){txtProblem.IsReadOnly=true;cmbEquipment.IsEnabled=false;cmbSoftware.IsEnabled=false;cmbSpecialist.IsEnabled=false;}
   }}catch(Exception ex){MessageBox.Show("Ошибка загрузки заявки: "+ex.GetBaseException().Message);}
  }
  private void BtnSave_Click(object sender,RoutedEventArgs e)
  {
   if(string.IsNullOrWhiteSpace(txtProblem.Text)||cmbStatus.SelectedValue==null||cmbEquipment.SelectedValue==null||cmbSpecialist.SelectedValue==null){MessageBox.Show("Заполните обязательные поля.");return;}
   try{using(var db=new RepairServiceDBEntities())
   {
    var r=db.Requests.Find(requestId);if(r==null){MessageBox.Show("Заявка больше не существует.");return;}
    string oldStatus=db.Statuses.Where(x=>x.StatusId==r.StatusId).Select(x=>x.StatusName).FirstOrDefault();int oldId=r.StatusId;
    if(currentUser==null || currentUser.RoleId!=3){r.ProblemDescription=txtProblem.Text.Trim();r.EquipmentId=Convert.ToInt32(cmbEquipment.SelectedValue);r.SoftwareId=cmbSoftware.SelectedValue==null?(int?)null:Convert.ToInt32(cmbSoftware.SelectedValue);r.SpecialistId=Convert.ToInt32(cmbSpecialist.SelectedValue);}r.StatusId=Convert.ToInt32(cmbStatus.SelectedValue);
    if(oldId!=r.StatusId){string newStatus=db.Statuses.Where(x=>x.StatusId==r.StatusId).Select(x=>x.StatusName).FirstOrDefault();db.WorkHistory.Add(new WorkHistory{RequestId=r.RequestId,ChangeDate=DateTime.Now,OldStatus=oldStatus,NewStatus=newStatus,Comment=string.IsNullOrWhiteSpace(txtComment.Text)?"Статус заявки изменён":txtComment.Text.Trim()});}
    else if(!string.IsNullOrWhiteSpace(txtComment.Text)){string current=db.Statuses.Where(x=>x.StatusId==r.StatusId).Select(x=>x.StatusName).FirstOrDefault();db.WorkHistory.Add(new WorkHistory{RequestId=r.RequestId,ChangeDate=DateTime.Now,OldStatus=current,NewStatus=current,Comment=txtComment.Text.Trim()});}
    db.SaveChanges();
   }
   MessageBox.Show("Изменения сохранены.","Готово",MessageBoxButton.OK,MessageBoxImage.Information);DialogResult=true;Close();}
   catch(Exception ex){MessageBox.Show("Не удалось сохранить изменения: "+ex.GetBaseException().Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}
  }
 }
}
