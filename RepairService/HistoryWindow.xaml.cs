using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace RepairService
{
 public partial class HistoryWindow : Window
 {
  public HistoryWindow(){InitializeComponent();LoadHistory();}
  private void LoadHistory(){try{using(var db=new RepairServiceDBEntities()){string s=txtSearch==null?"":txtSearch.Text.Trim();var q=db.WorkHistory.AsQueryable();int id;if(int.TryParse(s,out id))q=q.Where(x=>x.RequestId==id);else if(s.Length>0)q=q.Where(x=>x.Comment.Contains(s)||x.OldStatus.Contains(s)||x.NewStatus.Contains(s));dgHistory.ItemsSource=q.OrderByDescending(x=>x.ChangeDate).ToList();}}catch(Exception ex){MessageBox.Show("Ошибка загрузки истории: "+ex.GetBaseException().Message);}}
  private void txtSearch_TextChanged(object s,TextChangedEventArgs e){if(IsLoaded)LoadHistory();}
  private void BtnRefresh_Click(object s,RoutedEventArgs e){LoadHistory();}
 }
}
