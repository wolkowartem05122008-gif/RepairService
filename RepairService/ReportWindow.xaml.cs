using System;
using System.Linq;
using System.Data.Entity;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
namespace RepairService
{
 public class StatusReportRow{public string Name{get;set;}public int Count{get;set;}public double BarWidth{get;set;}}
 public class SpecialistReportRow{public string Specialist{get;set;}public int Count{get;set;}}
 public partial class ReportWindow : Window
 {
  private List<Requests> reportRequests=new List<Requests>();
  public ReportWindow(){InitializeComponent();LoadReport();}
  private void LoadReport()
  {
   try{using(var db=new RepairServiceDBEntities())
   {
    reportRequests=db.Requests.Include("Statuses").Include("Users1").Include("Users").Include("Equipment").Include("Software").ToList();int total=reportRequests.Count;txtTotal.Text=total.ToString();txtActive.Text=reportRequests.Count(x=>x.StatusId==1||x.StatusId==2).ToString();txtDone.Text=reportRequests.Count(x=>x.StatusId==3||x.StatusId==4).ToString();txtCancelled.Text=reportRequests.Count(x=>x.StatusId==5).ToString();
    var statuses=db.Statuses.OrderBy(x=>x.StatusId).Select(x=>new StatusReportRow{Name=x.StatusName,Count=x.Requests.Count()}).ToList();int max=statuses.Count==0?1:Math.Max(1,statuses.Max(x=>x.Count));foreach(var x in statuses)x.BarWidth=260.0*x.Count/max;itemsStatuses.ItemsSource=statuses;
    dgSpecialists.ItemsSource=reportRequests.GroupBy(x=>x.Users1==null?"Не назначен":x.Users1.LastName+" "+x.Users1.FirstName).Select(g=>new SpecialistReportRow{Specialist=g.Key,Count=g.Count()}).OrderByDescending(x=>x.Count).ToList();
   }}catch(Exception ex){MessageBox.Show("Не удалось сформировать отчёт: "+ex.GetBaseException().Message);}
  }
  private void BtnRefresh_Click(object s,RoutedEventArgs e){LoadReport();}
  private void BtnExport_Click(object s,RoutedEventArgs e)
  {
   var dlg=new SaveFileDialog{Filter="CSV-файл (*.csv)|*.csv",FileName="Отчёт_RepairDesk_"+DateTime.Now.ToString("yyyyMMdd_HHmm")+".csv"};if(dlg.ShowDialog()!=true)return;
   try{var sb=new StringBuilder();sb.AppendLine("Номер;Дата;Описание;Заявитель;Оборудование;Исполнитель;ПО;Статус");foreach(var r in reportRequests){sb.AppendLine(string.Join(";",new[]{r.RequestId.ToString(),r.RequestDate.ToString("dd.MM.yyyy HH:mm"),Csv(r.ProblemDescription),Csv(r.Users==null?"":r.Users.LastName+" "+r.Users.FirstName),Csv(r.Equipment==null?"":r.Equipment.EquipmentName),Csv(r.Users1==null?"":r.Users1.LastName+" "+r.Users1.FirstName),Csv(r.Software==null?"":r.Software.SoftwareName),Csv(r.Statuses==null?"":r.Statuses.StatusName)}));}File.WriteAllText(dlg.FileName,sb.ToString(),new UTF8Encoding(true));MessageBox.Show("Отчёт сохранён:\n"+dlg.FileName,"Экспорт завершён",MessageBoxButton.OK,MessageBoxImage.Information);}catch(Exception ex){MessageBox.Show("Ошибка экспорта: "+ex.Message);}
  }
  private string Csv(string s){return "\""+(s??"").Replace("\"","\"\"").Replace("\r"," ").Replace("\n"," ")+"\"";}
 }
}
