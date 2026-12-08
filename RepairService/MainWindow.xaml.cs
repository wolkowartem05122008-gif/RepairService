using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace RepairService
{
 public partial class MainWindow : Window
 {
  private readonly Users currentUser;
  private readonly int roleId;
  public MainWindow() : this(null) { }
  public MainWindow(Users user)
  {
   InitializeComponent(); currentUser=user; roleId=user==null?1:user.RoleId;
   txtCurrentUser.Text=user==null?"Демонстрационный режим":user.LastName+" "+user.FirstName;
   txtCurrentRole.Text=RoleTitle(roleId);
   ConfigureAccess(); LoadFilters(); LoadData();
  }
  private string RoleTitle(int id){return id==1?"Администратор":id==2?"Оператор":"Технический специалист";}
  private void ConfigureAccess()
  {
   bool admin=roleId==1, specialist=roleId==3;
   navUsers.Visibility=admin?Visibility.Visible:Visibility.Collapsed;
   navEquipment.Visibility=admin?Visibility.Visible:Visibility.Collapsed;
   navSoftware.Visibility=admin?Visibility.Visible:Visibility.Collapsed;
   navReports.Visibility=admin||roleId==2?Visibility.Visible:Visibility.Collapsed;
   btnAdd.Visibility=specialist?Visibility.Collapsed:Visibility.Visible;
   btnDelete.Visibility=admin?Visibility.Visible:Visibility.Collapsed;
  }
  private void LoadFilters()
  {
   using(var db=new RepairServiceDBEntities())
   {
    cmbFilterStatus.ItemsSource=db.Statuses.OrderBy(s=>s.StatusId).ToList(); cmbFilterStatus.DisplayMemberPath="StatusName"; cmbFilterStatus.SelectedValuePath="StatusId";
   }
   cmbFilterDate.Items.Add("За всё время"); cmbFilterDate.Items.Add("За сегодня"); cmbFilterDate.Items.Add("За неделю"); cmbFilterDate.Items.Add("За месяц"); cmbFilterDate.SelectedIndex=0;
  }
  private void LoadData()
  {
   try
   {
    using(var db=new RepairServiceDBEntities())
    {
     IQueryable<Requests> q=db.Requests.Include("Users").Include("Users1").Include("Statuses").Include("Equipment").Include("Software");
     if(roleId==3 && currentUser!=null) q=q.Where(x=>x.SpecialistId==currentUser.UserId);
     string s=txtSearch==null?"":txtSearch.Text.Trim();
     if(!string.IsNullOrWhiteSpace(s))
     {
      int id; bool numeric=int.TryParse(s,out id);
      q=q.Where(x=>(numeric && x.RequestId==id) || (x.ProblemDescription!=null && x.ProblemDescription.Contains(s)) || x.Users.LastName.Contains(s) || x.Users.FirstName.Contains(s) || x.Equipment.EquipmentName.Contains(s) || (x.Software!=null && x.Software.SoftwareName.Contains(s)) || x.Users1.LastName.Contains(s) || x.Users1.FirstName.Contains(s));
     }
     if(cmbFilterStatus!=null && cmbFilterStatus.SelectedValue!=null){int sid=Convert.ToInt32(cmbFilterStatus.SelectedValue); q=q.Where(x=>x.StatusId==sid);}
     if(cmbFilterDate!=null)
     {DateTime from=DateTime.MinValue; if(cmbFilterDate.SelectedIndex==1)from=DateTime.Today; else if(cmbFilterDate.SelectedIndex==2)from=DateTime.Today.AddDays(-7); else if(cmbFilterDate.SelectedIndex==3)from=DateTime.Today.AddMonths(-1); if(from>DateTime.MinValue)q=q.Where(x=>x.RequestDate>=from);}
     var rows=q.OrderByDescending(x=>x.RequestDate).ToList(); dgRequests.ItemsSource=rows; txtResults.Text="Показано: "+rows.Count;
     var visible=db.Requests.AsQueryable(); if(roleId==3 && currentUser!=null)visible=visible.Where(x=>x.SpecialistId==currentUser.UserId); txtTotal.Text=visible.Count().ToString(); txtNew.Text=visible.Count(x=>x.StatusId==1).ToString(); txtInWork.Text=visible.Count(x=>x.StatusId==2).ToString(); txtDone.Text=visible.Count(x=>x.StatusId==3 || x.StatusId==4).ToString();
    }
   }
   catch(Exception ex){MessageBox.Show("Ошибка загрузки заявок: "+ex.GetBaseException().Message,"База данных",MessageBoxButton.OK,MessageBoxImage.Error);}
  }
  private void txtSearch_TextChanged(object s,TextChangedEventArgs e){if(IsLoaded)LoadData();}
  private void Filter_Changed(object s,SelectionChangedEventArgs e){if(IsLoaded)LoadData();}
  private Requests Selected(){return dgRequests.SelectedItem as Requests;}
  private void BtnAdd_Click(object s,RoutedEventArgs e){var w=new AddRequestWindow(currentUser);if(w.ShowDialog()==true)LoadData();}
  private void BtnEdit_Click(object s,RoutedEventArgs e){var r=Selected();if(r==null){MessageBox.Show("Выберите заявку в таблице.");return;}var w=new EditRequestWindow(r,currentUser);if(w.ShowDialog()==true)LoadData();}
  private void BtnDelete_Click(object s,RoutedEventArgs e)
  {
   var r=Selected();if(r==null){MessageBox.Show("Выберите заявку.");return;}
   if(MessageBox.Show("Удалить заявку №"+r.RequestId+" и всю связанную историю?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;
   try{using(var db=new RepairServiceDBEntities()){var h=db.WorkHistory.Where(x=>x.RequestId==r.RequestId).ToList();db.WorkHistory.RemoveRange(h);var item=db.Requests.Find(r.RequestId);if(item!=null)db.Requests.Remove(item);db.SaveChanges();}LoadData();}
   catch(Exception ex){MessageBox.Show("Не удалось удалить заявку: "+ex.GetBaseException().Message);}
  }
  private void BtnEquipment_Click(object s,RoutedEventArgs e){new EquipmentWindow().ShowDialog();LoadData();}
  private void BtnSoftware_Click(object s,RoutedEventArgs e){new SoftwareWindow().ShowDialog();LoadData();}
  private void BtnHistory_Click(object s,RoutedEventArgs e){new HistoryWindow().ShowDialog();}
  private void BtnUsers_Click(object s,RoutedEventArgs e){if(roleId==1)new UsersWindow().ShowDialog();}
  private void BtnReport_Click(object s,RoutedEventArgs e){new ReportWindow().ShowDialog();}
  private void NavRequests_Click(object s,RoutedEventArgs e){txtSearch.Clear();cmbFilterStatus.SelectedIndex=-1;cmbFilterDate.SelectedIndex=0;LoadData();}
  private void BtnLogout_Click(object s,RoutedEventArgs e){if(MessageBox.Show("Завершить текущий сеанс?","Выход",MessageBoxButton.YesNo)==MessageBoxResult.Yes){var w=new LoginWindow();w.Show();Close();}}
  private void dgRequests_SelectionChanged(object s,SelectionChangedEventArgs e){bool selected=Selected()!=null;btnEdit.IsEnabled=selected;btnDelete.IsEnabled=selected&&roleId==1;}
 }
}
