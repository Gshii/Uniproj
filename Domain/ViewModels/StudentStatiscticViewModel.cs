namespace DbWebApplication.ViewModels;

public class StudentStatiscticViewModel
{
    public SubjectStat Best { get; set; } = new SubjectStat();
    public SubjectStat Average { get; set; } = new SubjectStat();
    public SubjectStat Worst { get; set; } = new SubjectStat();

}

public class SubjectStat
{
    public string SubjectName { get; set; } = "";
    public int Grade { get; set; }
}