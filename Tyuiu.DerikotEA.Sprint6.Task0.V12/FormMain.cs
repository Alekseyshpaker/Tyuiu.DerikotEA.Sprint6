using Tyuiu.DerikotEA.Sprint6.Task0.V12.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task0.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }


# 1. Создаём три проекта для Task1.V17 (WinForms + Lib + Test)
dotnet new winforms -n Tyuiu.DerikotEA.Sprint6.Task1.V17
dotnet new classlib -n Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib
dotnet new mstest -n Tyuiu.DerikotEA.Sprint6.Task1.V17.Test

# 2. Добавляем проекты в решение и связываем их
SLN_FILE=$(ls *.sln* | head -n 1)
dotnet sln "$SLN_FILE" add Tyuiu.DerikotEA.Sprint6.Task1.V17/Tyuiu.DerikotEA.Sprint6.Task1.V17.csproj
dotnet sln "$SLN_FILE" add Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib/Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib.csproj
dotnet sln "$SLN_FILE" add Tyuiu.DerikotEA.Sprint6.Task1.V17.Test/Tyuiu.DerikotEA.Sprint6.Task1.V17.Test.csproj

dotnet add Tyuiu.DerikotEA.Sprint6.Task1.V17 reference Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib
dotnet add Tyuiu.DerikotEA.Sprint6.Task1.V17.Test reference Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib

# 3. Копируем .dll внутрь .Lib, настраиваем .csproj под net8.0 и подключаем локально
cp tyuiu.cources.programming.interfaces.dll Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib/
cat << 'EOF' > Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib/Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib.csproj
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
