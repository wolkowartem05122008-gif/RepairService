using System;
using System.Linq;
using System.Data.Entity;
using System.Windows;

namespace RepairService
{
 public partial class LoginWindow : Window
 {
  public LoginWindow(){InitializeComponent(); txtLogin.Focus();}
  private void BtnLogin_Click(object sender, RoutedEventArgs e)
  {
   if(string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
   { MessageBox.Show("Введите логин и пароль.","Авторизация",MessageBoxButton.OK,MessageBoxImage.Warning); return; }
   try
   {
    using(var db=new RepairServiceDBEntities())
    {
     var user=db.Users.Include("Roles").FirstOrDefault(x=>x.Login==txtLogin.Text.Trim());
     if(user==null || !PasswordHasher.Verify(txtPassword.Password,user.PasswordHash)){MessageBox.Show("Неверный логин или пароль.","Авторизация",MessageBoxButton.OK,MessageBoxImage.Error); txtPassword.Clear(); txtPassword.Focus(); return;}
     if(!PasswordHasher.IsCurrentHash(user.PasswordHash)) { user.PasswordHash=PasswordHasher.Hash(txtPassword.Password); db.SaveChanges(); }
     var main=new MainWindow(user); main.Show(); Close();
    }
   }
   catch(Exception ex){MessageBox.Show("Не удалось подключиться к базе данных. Проверьте SQL Server и строку подключения.\n\n"+ex.GetBaseException().Message,"Ошибка подключения",MessageBoxButton.OK,MessageBoxImage.Error);}
  }
 }
}
