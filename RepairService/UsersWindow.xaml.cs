using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
namespace RepairService
{
 public partial class UsersWindow : Window
 {
  public UsersWindow(){InitializeComponent();using(var db=new RepairServiceDBEntities()){cmbRole.ItemsSource=db.Roles.OrderBy(x=>x.RoleId).ToList();cmbRole.DisplayMemberPath="RoleName";cmbRole.SelectedValuePath="RoleId";cmbRole.SelectedValue=2;}LoadData();}
  private void LoadData(){try{using(var db=new RepairServiceDBEntities()){dgUsers.ItemsSource=db.Users.Include("Roles").OrderBy(x=>x.LastName).ToList();}}catch(Exception ex){MessageBox.Show("Ошибка загрузки пользователей: "+ex.GetBaseException().Message);}}
  private void BtnAdd_Click(object sender,RoutedEventArgs e)
  {
   if(string.IsNullOrWhiteSpace(txtLastName.Text)||string.IsNullOrWhiteSpace(txtFirstName.Text)||string.IsNullOrWhiteSpace(txtLogin.Text)||string.IsNullOrWhiteSpace(txtPassword.Password)||cmbRole.SelectedValue==null){MessageBox.Show("Заполните фамилию, имя, логин, пароль и роль.");return;}
   try{using(var db=new RepairServiceDBEntities()){string login=txtLogin.Text.Trim();if(db.Users.Any(x=>x.Login==login)){MessageBox.Show("Пользователь с таким логином уже существует.");return;}db.Users.Add(new Users{LastName=txtLastName.Text.Trim(),FirstName=txtFirstName.Text.Trim(),Phone=txtPhone.Text.Trim(),Login=login,PasswordHash=PasswordHasher.Hash(txtPassword.Password),RoleId=Convert.ToInt32(cmbRole.SelectedValue)});db.SaveChanges();}
   txtLastName.Clear();txtFirstName.Clear();txtPhone.Clear();txtLogin.Clear();txtPassword.Clear();LoadData();MessageBox.Show("Пользователь добавлен.");}catch(Exception ex){MessageBox.Show("Ошибка добавления: "+ex.GetBaseException().Message);}
  }

  private void BtnSetRole_Click(object sender,RoutedEventArgs e)
  {
   var selected=dgUsers.SelectedItem as Users;if(selected==null){MessageBox.Show("Выберите пользователя.");return;}if(selected.UserId==1){MessageBox.Show("Нельзя изменить роль основной учётной записи администратора.");return;}if(cmbRole.SelectedValue==null){MessageBox.Show("Выберите роль.");return;}
   if(MessageBox.Show("Изменить роль пользователя «"+selected.LastName+" "+selected.FirstName+"»?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
   try{using(var db=new RepairServiceDBEntities()){var user=db.Users.Find(selected.UserId);user.RoleId=Convert.ToInt32(cmbRole.SelectedValue);db.SaveChanges();}LoadData();MessageBox.Show("Роль пользователя обновлена.");}catch(Exception ex){MessageBox.Show("Не удалось изменить роль: "+ex.GetBaseException().Message);}
  }
  private void BtnDelete_Click(object sender,RoutedEventArgs e)
  {
   var selected=dgUsers.SelectedItem as Users;if(selected==null){MessageBox.Show("Выберите пользователя.");return;}if(selected.UserId==1){MessageBox.Show("Нельзя удалить основную учётную запись администратора.");return;}if(MessageBox.Show("Удалить пользователя «"+selected.LastName+" "+selected.FirstName+"»?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;
   try{using(var db=new RepairServiceDBEntities()){var user=db.Users.Find(selected.UserId);db.Users.Remove(user);db.SaveChanges();}LoadData();}catch(Exception ex){MessageBox.Show("Пользователь связан с заявками и не может быть удалён. Сначала переназначьте его заявки.\n\n"+ex.GetBaseException().Message);}
  }
 }
}
