using Tyuiu.DerikotEA.Sprint6.Task3.V21.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task3.V21
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5]
        {
            {  26, -15,  7,  1, -4 },
            {  14,  26, 22, 17, 27 },
            {  -8,  31, 22, 34,  4 },
            { -18,  16, -2, 16, 27 },
            {   5,   2, -4, 16, 15 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewInput_DEA.ColumnCount = columns;
            dataGridViewInput_DEA.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewInput_DEA.Columns[i].Width = 45;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewInput_DEA.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_DEA_Click(object sender, EventArgs e)
        {

cd ~/RiderProjects/Tyuiu.DerikotEA.Sprint6

dotnet new winforms -n Tyuiu.DerikotEA.Sprint6.Task4.V25
dotnet new classlib -n Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib
dotnet new mstest -n Tyuiu.DerikotEA.Sprint6.Task4.V25.Test

SLN_FILE=$(ls *.sln* | head -n 1)
dotnet sln "$SLN_FILE" add Tyuiu.DerikotEA.Sprint6.Task4.V25/Tyuiu.DerikotEA.Sprint6.Task4.V25.csproj Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib/Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib.csproj Tyuiu.DerikotEA.Sprint6.Task4.V25.Test/Tyuiu.DerikotEA.Sprint6.Task4.V25.Test.csproj

dotnet add Tyuiu.DerikotEA.Sprint6.Task4.V25 reference Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib
dotnet add Tyuiu.DerikotEA.Sprint6.Task4.V25.Test reference Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib

cp tyuiu.cources.programming.interfaces.dll Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib/
cat << 'EOF' > Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib/Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib.csproj
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="tyuiu.cources.programming.interfaces">
      <HintPath>tyuiu.cources.programming.interfaces.dll</HintPath>
    </Reference>
  </ItemGroup>
</Project>
