# WPF & XAML Quick Reference Cheat Sheet

## XAML Basics

```xml
<!-- Element with attributes -->
<Button Content="Click Me" Width="100" Height="30"/>

<!-- Element with property elements -->
<Button Width="100">
    <Button.Content>
        <StackPanel Orientation="Horizontal">
            <Image Source="icon.png"/>
            <TextBlock Text="Click"/>
        </StackPanel>
    </Button.Content>
</Button>

<!-- Attached properties -->
<TextBlock Grid.Row="1" Grid.Column="2" DockPanel.Dock="Top"/>

<!-- Namespaces -->
xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
xmlns:local="clr-namespace:MyApp"
xmlns:vm="clr-namespace:MyApp.ViewModels"
```

## Layout Containers

### StackPanel
```xml
<!-- Vertical (default) -->
<StackPanel>
    <Button Content="First"/>
    <Button Content="Second"/>
</StackPanel>

<!-- Horizontal -->
<StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
    <Button Content="A" Margin="5"/>
    <Button Content="B" Margin="5"/>
</StackPanel>
```

### Grid
```xml
<Grid>
    <!-- Define rows -->
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>      <!-- Size to content -->
        <RowDefinition Height="*"/>         <!-- Fill remaining -->
        <RowDefinition Height="2*"/>        <!-- 2x the * size -->
        <RowDefinition Height="100"/>       <!-- Fixed pixels -->
    </Grid.RowDefinitions>

    <!-- Define columns -->
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="200"/>
        <ColumnDefinition Width="*"/>
    </Grid.ColumnDefinitions>

    <!-- Place elements -->
    <TextBlock Grid.Row="0" Grid.Column="0" Text="Top Left"/>
    <TextBlock Grid.Row="0" Grid.Column="1" Text="Top Right"/>
    <TextBlock Grid.Row="1" Grid.Column="0" Grid.ColumnSpan="2" Text="Spans both"/>
    <TextBlock Grid.Row="2" Grid.Column="1" Grid.RowSpan="2" Text="Spans rows"/>
</Grid>
```

### DockPanel
```xml
<DockPanel LastChildFill="True">
    <Menu DockPanel.Dock="Top"/>
    <StatusBar DockPanel.Dock="Bottom"/>
    <TreeView DockPanel.Dock="Left" Width="200"/>
    <ContentControl/>  <!-- Fills remaining (LastChildFill) -->
</DockPanel>
```

### WrapPanel
```xml
<!-- Items wrap to next line when no space -->
<WrapPanel>
    <Button Content="1" Width="100"/>
    <Button Content="2" Width="100"/>
    <Button Content="3" Width="100"/>
</WrapPanel>
```

### UniformGrid
```xml
<!-- Equal-sized cells -->
<UniformGrid Columns="3" Rows="2">
    <Button Content="1"/>
    <Button Content="2"/>
    <Button Content="3"/>
    <Button Content="4"/>
    <Button Content="5"/>
    <Button Content="6"/>
</UniformGrid>
```

## Common Controls

### Text
```xml
<!-- Display text -->
<TextBlock Text="Read only text"
           FontSize="16"
           FontWeight="Bold"
           Foreground="Blue"
           TextWrapping="Wrap"/>

<!-- Editable text -->
<TextBox Text="{Binding UserInput, UpdateSourceTrigger=PropertyChanged}"
         Width="200"
         MaxLength="50"
         AcceptsReturn="True"/>

<!-- Password -->
<PasswordBox PasswordChar="*"/>

<!-- Rich text -->
<RichTextBox>
    <FlowDocument>
        <Paragraph>Formatted text here</Paragraph>
    </FlowDocument>
</RichTextBox>
```

### Buttons
```xml
<!-- Standard button -->
<Button Content="Click Me"
        Command="{Binding ClickCommand}"
        IsEnabled="{Binding CanClick}"/>

<!-- Button with icon -->
<Button Command="{Binding SaveCommand}">
    <StackPanel Orientation="Horizontal">
        <Image Source="save.png" Width="16"/>
        <TextBlock Text="Save" Margin="5,0,0,0"/>
    </StackPanel>
</Button>

<!-- Toggle button -->
<ToggleButton Content="Toggle" IsChecked="{Binding IsToggled}"/>

<!-- Radio buttons -->
<StackPanel>
    <RadioButton Content="Option A" GroupName="Options" IsChecked="{Binding IsOptionA}"/>
    <RadioButton Content="Option B" GroupName="Options" IsChecked="{Binding IsOptionB}"/>
</StackPanel>

<!-- Checkbox -->
<CheckBox Content="Enable feature" IsChecked="{Binding IsEnabled}"/>
```

### Lists & Selection
```xml
<!-- ComboBox (dropdown) -->
<ComboBox ItemsSource="{Binding Options}"
          SelectedItem="{Binding SelectedOption}"
          DisplayMemberPath="Name"/>

<!-- ListBox -->
<ListBox ItemsSource="{Binding Items}"
         SelectedItem="{Binding SelectedItem}"
         SelectionMode="Extended">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <TextBlock Text="{Binding Name}"/>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>

<!-- ListView -->
<ListView ItemsSource="{Binding Items}">
    <ListView.View>
        <GridView>
            <GridViewColumn Header="Name" DisplayMemberBinding="{Binding Name}"/>
            <GridViewColumn Header="Value" DisplayMemberBinding="{Binding Value}"/>
        </GridView>
    </ListView.View>
</ListView>
```

### DataGrid
```xml
<DataGrid ItemsSource="{Binding Items}"
          SelectedItem="{Binding SelectedItem}"
          AutoGenerateColumns="False"
          CanUserAddRows="False"
          IsReadOnly="True"
          SelectionMode="Single">

    <DataGrid.Columns>
        <!-- Text column -->
        <DataGridTextColumn Header="Symbol"
                            Binding="{Binding Symbol}"
                            Width="80"/>

        <!-- Formatted column -->
        <DataGridTextColumn Header="Price"
                            Binding="{Binding Price, StringFormat=C2}"
                            Width="100"/>

        <!-- Template column (custom content) -->
        <DataGridTemplateColumn Header="Actions" Width="100">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <Button Content="Delete"
                            Command="{Binding DataContext.DeleteCommand,
                                      RelativeSource={RelativeSource AncestorType=DataGrid}}"
                            CommandParameter="{Binding}"/>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
    </DataGrid.Columns>
</DataGrid>
```

### Other Controls
```xml
<!-- Slider -->
<Slider Minimum="0" Maximum="100" Value="{Binding SliderValue}"/>

<!-- ProgressBar -->
<ProgressBar Minimum="0" Maximum="100" Value="{Binding Progress}"/>
<ProgressBar IsIndeterminate="True"/>  <!-- Animated, unknown progress -->

<!-- DatePicker -->
<DatePicker SelectedDate="{Binding SelectedDate}"/>

<!-- Image -->
<Image Source="image.png" Stretch="Uniform"/>

<!-- Border -->
<Border BorderBrush="Gray"
        BorderThickness="1"
        CornerRadius="5"
        Padding="10">
    <TextBlock Text="Content inside border"/>
</Border>

<!-- Expander -->
<Expander Header="Click to expand" IsExpanded="True">
    <TextBlock Text="Hidden content"/>
</Expander>

<!-- TabControl -->
<TabControl>
    <TabItem Header="Tab 1">
        <TextBlock Text="Content 1"/>
    </TabItem>
    <TabItem Header="Tab 2">
        <TextBlock Text="Content 2"/>
    </TabItem>
</TabControl>

<!-- ScrollViewer -->
<ScrollViewer VerticalScrollBarVisibility="Auto">
    <!-- Long content here -->
</ScrollViewer>
```

## Data Binding

### Basic Binding
```xml
<!-- One-way (default) - Source to Target -->
<TextBlock Text="{Binding Username}"/>

<!-- Two-way - Both directions -->
<TextBox Text="{Binding Username, Mode=TwoWay}"/>

<!-- One-time - Only at startup -->
<TextBlock Text="{Binding Version, Mode=OneTime}"/>

<!-- One-way to source -->
<TextBox Text="{Binding SearchText, Mode=OneWayToSource}"/>
```

### Binding Options
```xml
<!-- String formatting -->
<TextBlock Text="{Binding Price, StringFormat=C2}"/>          <!-- $1,234.56 -->
<TextBlock Text="{Binding Price, StringFormat={}{0:N2}}"/>    <!-- 1,234.56 -->
<TextBlock Text="{Binding Date, StringFormat=MM/dd/yyyy}"/>   <!-- 03/31/2026 -->
<TextBlock Text="{Binding Percent, StringFormat=P1}"/>        <!-- 12.3% -->
<TextBlock Text="{Binding Value, StringFormat='Total: {0}'}" />

<!-- Fallback and null values -->
<TextBlock Text="{Binding Name, FallbackValue='Unknown'}"/>
<TextBlock Text="{Binding Name, TargetNullValue='N/A'}"/>

<!-- Update trigger -->
<TextBox Text="{Binding Search, UpdateSourceTrigger=PropertyChanged}"/>
```

### Binding to Other Elements
```xml
<!-- Bind to another element's property -->
<Slider x:Name="slider" Minimum="0" Maximum="100"/>
<TextBlock Text="{Binding Value, ElementName=slider}"/>

<!-- Bind to self -->
<TextBox Text="{Binding ActualWidth, RelativeSource={RelativeSource Self}}"/>

<!-- Bind to parent -->
<Button Command="{Binding DataContext.SaveCommand,
                  RelativeSource={RelativeSource AncestorType=Window}}"/>
```

### Converters
```xml
<!-- Define converter in resources -->
<Window.Resources>
    <local:BoolToVisibilityConverter x:Key="BoolToVis"/>
</Window.Resources>

<!-- Use converter -->
<Button Visibility="{Binding IsAdmin, Converter={StaticResource BoolToVis}}"/>

<!-- Converter with parameter -->
<TextBlock Foreground="{Binding PnL,
                        Converter={StaticResource PnLColorConverter},
                        ConverterParameter=threshold}"/>
```

### MultiBinding
```xml
<TextBlock>
    <TextBlock.Text>
        <MultiBinding StringFormat="{}{0} - {1}">
            <Binding Path="FirstName"/>
            <Binding Path="LastName"/>
        </MultiBinding>
    </TextBlock.Text>
</TextBlock>
```

## Styles & Templates

### Basic Style
```xml
<Window.Resources>
    <!-- Named style -->
    <Style x:Key="HeaderStyle" TargetType="TextBlock">
        <Setter Property="FontSize" Value="24"/>
        <Setter Property="FontWeight" Value="Bold"/>
        <Setter Property="Foreground" Value="Navy"/>
    </Style>

    <!-- Default style (applies to all TextBlocks) -->
    <Style TargetType="TextBlock">
        <Setter Property="FontFamily" Value="Segoe UI"/>
    </Style>
</Window.Resources>

<!-- Use named style -->
<TextBlock Style="{StaticResource HeaderStyle}" Text="Title"/>
```

### Style Inheritance
```xml
<Style x:Key="BaseButton" TargetType="Button">
    <Setter Property="Padding" Value="10,5"/>
    <Setter Property="Margin" Value="5"/>
</Style>

<Style x:Key="PrimaryButton" TargetType="Button" BasedOn="{StaticResource BaseButton}">
    <Setter Property="Background" Value="Blue"/>
    <Setter Property="Foreground" Value="White"/>
</Style>
```

### Triggers
```xml
<Style TargetType="Button">
    <Setter Property="Background" Value="LightGray"/>
    <Style.Triggers>
        <!-- Property trigger -->
        <Trigger Property="IsMouseOver" Value="True">
            <Setter Property="Background" Value="LightBlue"/>
        </Trigger>

        <!-- Data trigger (from binding) -->
        <DataTrigger Binding="{Binding IsProfitable}" Value="True">
            <Setter Property="Foreground" Value="Green"/>
        </DataTrigger>

        <!-- Multi trigger -->
        <MultiTrigger>
            <MultiTrigger.Conditions>
                <Condition Property="IsMouseOver" Value="True"/>
                <Condition Property="IsPressed" Value="True"/>
            </MultiTrigger.Conditions>
            <Setter Property="Background" Value="DarkBlue"/>
        </MultiTrigger>
    </Style.Triggers>
</Style>
```

### Data Templates
```xml
<!-- How to display an object -->
<DataTemplate DataType="{x:Type local:Stock}">
    <StackPanel Orientation="Horizontal">
        <TextBlock Text="{Binding Symbol}" FontWeight="Bold" Width="60"/>
        <TextBlock Text="{Binding Price, StringFormat=C2}"/>
    </StackPanel>
</DataTemplate>

<!-- Named template for ItemTemplate -->
<DataTemplate x:Key="StockTemplate">
    <Border BorderBrush="Gray" BorderThickness="1" Padding="5">
        <TextBlock Text="{Binding Symbol}"/>
    </Border>
</DataTemplate>

<ListBox ItemsSource="{Binding Stocks}"
         ItemTemplate="{StaticResource StockTemplate}"/>
```

### Control Templates
```xml
<!-- Completely redefine how a button looks -->
<ControlTemplate x:Key="RoundButton" TargetType="Button">
    <Grid>
        <Ellipse Fill="{TemplateBinding Background}"/>
        <ContentPresenter HorizontalAlignment="Center"
                          VerticalAlignment="Center"/>
    </Grid>
</ControlTemplate>

<Button Template="{StaticResource RoundButton}" Content="OK"/>
```

## Resources

### Static vs Dynamic
```xml
<!-- StaticResource - Resolved once at load time -->
<TextBlock Style="{StaticResource HeaderStyle}"/>

<!-- DynamicResource - Can change at runtime -->
<TextBlock Foreground="{DynamicResource ThemeColor}"/>
```

### Resource Hierarchy
```xml
<!-- App-level (available everywhere) -->
<!-- In App.xaml -->
<Application.Resources>
    <SolidColorBrush x:Key="PrimaryBrush" Color="Blue"/>
</Application.Resources>

<!-- Window-level -->
<Window.Resources>
    <Style x:Key="LocalStyle" TargetType="Button"/>
</Window.Resources>

<!-- Control-level -->
<StackPanel>
    <StackPanel.Resources>
        <Style TargetType="TextBlock">
            <Setter Property="Margin" Value="5"/>
        </Style>
    </StackPanel.Resources>
</StackPanel>
```

## Commands

### In XAML
```xml
<!-- Button command -->
<Button Content="Save" Command="{Binding SaveCommand}"/>

<!-- Command with parameter -->
<Button Content="Delete"
        Command="{Binding DeleteCommand}"
        CommandParameter="{Binding SelectedItem}"/>

<!-- Keyboard shortcut -->
<Window.InputBindings>
    <KeyBinding Key="S" Modifiers="Ctrl" Command="{Binding SaveCommand}"/>
    <KeyBinding Key="F5" Command="{Binding RefreshCommand}"/>
</Window.InputBindings>
```

### In ViewModel (with CommunityToolkit.Mvvm)
```csharp
[RelayCommand]
private void Save()
{
    // Execute save
}

[RelayCommand]
private async Task SaveAsync()
{
    await _service.SaveAsync();
}

[RelayCommand(CanExecute = nameof(CanDelete))]
private void Delete(Item item)
{
    Items.Remove(item);
}

private bool CanDelete(Item item) => item != null;
```

## Common Patterns

### MVVM View-ViewModel Connection
```xml
<!-- Option 1: In XAML -->
<Window.DataContext>
    <vm:MainViewModel/>
</Window.DataContext>

<!-- Option 2: In Resources with DataTemplate -->
<Window.Resources>
    <DataTemplate DataType="{x:Type vm:DashboardViewModel}">
        <views:DashboardView/>
    </DataTemplate>
</Window.Resources>
```

### Content Switching
```xml
<!-- ContentControl switches content based on ViewModel type -->
<ContentControl Content="{Binding CurrentViewModel}">
    <ContentControl.Resources>
        <DataTemplate DataType="{x:Type vm:HomeViewModel}">
            <views:HomeView/>
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:SettingsViewModel}">
            <views:SettingsView/>
        </DataTemplate>
    </ContentControl.Resources>
</ContentControl>
```

### Validation
```xml
<TextBox>
    <TextBox.Text>
        <Binding Path="Email" UpdateSourceTrigger="PropertyChanged">
            <Binding.ValidationRules>
                <local:EmailValidationRule/>
            </Binding.ValidationRules>
        </Binding>
    </TextBox.Text>
</TextBox>

<!-- Show validation error -->
<TextBlock Text="{Binding (Validation.Errors)[0].ErrorContent,
                  ElementName=emailTextBox}"
           Foreground="Red"/>
```

## Useful Attributes

```xml
<!-- Naming elements -->
<TextBox x:Name="myTextBox"/>

<!-- Design-time data -->
d:DataContext="{d:DesignInstance vm:MainViewModel}"
d:DesignHeight="400"
d:DesignWidth="600"

<!-- Visibility -->
Visibility="Visible"     <!-- Shown -->
Visibility="Hidden"      <!-- Hidden but takes space -->
Visibility="Collapsed"   <!-- Hidden and no space -->

<!-- Alignment -->
HorizontalAlignment="Left|Center|Right|Stretch"
VerticalAlignment="Top|Center|Bottom|Stretch"
HorizontalContentAlignment="Left|Center|Right|Stretch"
VerticalContentAlignment="Top|Center|Bottom|Stretch"

<!-- Margin and Padding -->
Margin="10"              <!-- All sides -->
Margin="10,20"           <!-- Left/Right, Top/Bottom -->
Margin="10,20,30,40"     <!-- Left, Top, Right, Bottom -->
Padding="5"              <!-- Inside the control -->
```

## Debugging Bindings

```xml
<!-- Add to binding to see debug output -->
<TextBlock Text="{Binding Name, diag:PresentationTraceSources.TraceLevel=High}"/>

<!-- Check Output window for binding errors -->
```

In C# (App.xaml.cs):
```csharp
// Enable binding error logging
System.Diagnostics.PresentationTraceSources.DataBindingSource.Switch.Level =
    System.Diagnostics.SourceLevels.Critical;
```
