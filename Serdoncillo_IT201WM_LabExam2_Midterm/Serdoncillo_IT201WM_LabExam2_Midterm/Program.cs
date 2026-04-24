namespace Serdoncillo_IT201WM_LabExam2_Midterm;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Lesson3_Example2());
    }
}
