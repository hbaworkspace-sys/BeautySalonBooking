using System.Windows.Input;
namespace BeautySalonBooking.Maui.Components.Input;

public partial class FileUploadView : ContentView
{
    public event EventHandler? Tapped;
    public event EventHandler? RemoveRequested;
    public event EventHandler? PreviewRequested;

    public FileUploadView()
    {
        InitializeComponent();

        UpdateTitle();
        UpdateSubtitle();
        UpdateFileName();
        UpdateFileSizeText();
        UpdatePreviewSource();
        UpdateHasFile();
        UpdateIsUploaded();
        UpdateIsBusy();
        UpdateErrorMessage();
        UpdateFileTypeText();
    }

    #region Title

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(FileUploadView),
            string.Empty,
            propertyChanged: OnTitleChanged);

    private static void OnTitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateTitle();
    }

    private void UpdateTitle()
    {
        TitleLabel.Text = Title;
    }

    #endregion

    #region Subtitle

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(
            nameof(Subtitle),
            typeof(string),
            typeof(FileUploadView),
            string.Empty,
            propertyChanged: OnSubtitleChanged);

    private static void OnSubtitleChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateSubtitle();
    }

    private void UpdateSubtitle()
    {
        SubtitleLabel.Text = Subtitle;
    }

    #endregion

    #region Command

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(FileUploadView));

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(FileUploadView));

    #endregion

    #region RemoveCommand

    public ICommand? RemoveCommand
    {
        get => (ICommand?)GetValue(RemoveCommandProperty);
        set => SetValue(RemoveCommandProperty, value);
    }

    public static readonly BindableProperty RemoveCommandProperty =
        BindableProperty.Create(
            nameof(RemoveCommand),
            typeof(ICommand),
            typeof(FileUploadView));

    public object? RemoveCommandParameter
    {
        get => GetValue(RemoveCommandParameterProperty);
        set => SetValue(RemoveCommandParameterProperty, value);
    }

    public static readonly BindableProperty RemoveCommandParameterProperty =
        BindableProperty.Create(
            nameof(RemoveCommandParameter),
            typeof(object),
            typeof(FileUploadView));

    #endregion

    #region PreviewCommand

    public ICommand? PreviewCommand
    {
        get => (ICommand?)GetValue(PreviewCommandProperty);
        set => SetValue(PreviewCommandProperty, value);
    }

    public static readonly BindableProperty PreviewCommandProperty =
        BindableProperty.Create(
            nameof(PreviewCommand),
            typeof(ICommand),
            typeof(FileUploadView));

    public object? PreviewCommandParameter
    {
        get => GetValue(PreviewCommandParameterProperty);
        set => SetValue(PreviewCommandParameterProperty, value);
    }

    public static readonly BindableProperty PreviewCommandParameterProperty =
        BindableProperty.Create(
            nameof(PreviewCommandParameter),
            typeof(object),
            typeof(FileUploadView));

    #endregion

    #region File

    public FileResult? File
    {
        get => (FileResult?)GetValue(FileProperty);
        set => SetValue(FileProperty, value);
    }

    public static readonly BindableProperty FileProperty =
        BindableProperty.Create(
            nameof(File),
            typeof(FileResult),
            typeof(FileUploadView),
            null,
            BindingMode.TwoWay,
            propertyChanged: OnFileChanged);

    private static void OnFileChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not FileUploadView control)
            return;

        if (newValue is FileResult file)
        {
            if (string.IsNullOrWhiteSpace(control.FileName))
                control.FileName = file.FileName;

            control.HasFile = true;
        }

        control.UpdateHasFile();
    }

    #endregion

    #region FileName

    public string FileName
    {
        get => (string)GetValue(FileNameProperty);
        set => SetValue(FileNameProperty, value);
    }

    public static readonly BindableProperty FileNameProperty =
        BindableProperty.Create(
            nameof(FileName),
            typeof(string),
            typeof(FileUploadView),
            string.Empty,
            propertyChanged: OnFileNameChanged);

    private static void OnFileNameChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateFileName();
    }

    private void UpdateFileName()
    {
        FileNameLabel.Text = FileName;
    }

    #endregion

    #region FileSizeText

    public string FileSizeText
    {
        get => (string)GetValue(FileSizeTextProperty);
        set => SetValue(FileSizeTextProperty, value);
    }

    public static readonly BindableProperty FileSizeTextProperty =
        BindableProperty.Create(
            nameof(FileSizeText),
            typeof(string),
            typeof(FileUploadView),
            string.Empty,
            propertyChanged: OnFileSizeTextChanged);

    private static void OnFileSizeTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateFileSizeText();
    }

    private void UpdateFileSizeText()
    {
        FileSizeLabel.Text = FileSizeText;
        FileSizeLabel.IsVisible = !string.IsNullOrWhiteSpace(FileSizeText);
    }

    #endregion

    #region PreviewSource

    public ImageSource? PreviewSource
    {
        get => (ImageSource?)GetValue(PreviewSourceProperty);
        set => SetValue(PreviewSourceProperty, value);
    }

    public static readonly BindableProperty PreviewSourceProperty =
        BindableProperty.Create(
            nameof(PreviewSource),
            typeof(ImageSource),
            typeof(FileUploadView),
            null,
            propertyChanged: OnPreviewSourceChanged);

    private static void OnPreviewSourceChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdatePreviewSource();
    }

    private void UpdatePreviewSource()
    {
        PreviewImage.Source = PreviewSource;
        PreviewImage.IsVisible = PreviewSource is not null;
        FileIconLabel.IsVisible = PreviewSource is null && HasFile;
    }

    #endregion

    #region FileTypeText

    public string FileTypeText
    {
        get => (string)GetValue(FileTypeTextProperty);
        set => SetValue(FileTypeTextProperty, value);
    }

    public static readonly BindableProperty FileTypeTextProperty =
        BindableProperty.Create(
            nameof(FileTypeText),
            typeof(string),
            typeof(FileUploadView),
            "فایل",
            propertyChanged: OnFileTypeTextChanged);

    private static void OnFileTypeTextChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateFileTypeText();
    }

    private void UpdateFileTypeText()
    {
        FileIconLabel.Text = FileTypeText;
    }

    #endregion

    #region HasFile

    public bool HasFile
    {
        get => (bool)GetValue(HasFileProperty);
        set => SetValue(HasFileProperty, value);
    }

    public static readonly BindableProperty HasFileProperty =
        BindableProperty.Create(
            nameof(HasFile),
            typeof(bool),
            typeof(FileUploadView),
            false,
            BindingMode.TwoWay,
            propertyChanged: OnHasFileChanged);

    private static void OnHasFileChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateHasFile();
    }

    private void UpdateHasFile()
    {
        EmptyStateLayout.IsVisible = !HasFile && !IsBusy;
        FileStateLayout.IsVisible = HasFile && !IsBusy;

        RemoveButton.IsVisible = HasFile && !IsBusy;
        PreviewButton.IsVisible = HasFile && !IsBusy;

        UpdatePreviewSource();
        UpdateIsUploaded();
    }

    #endregion

    #region IsUploaded

    public bool IsUploaded
    {
        get => (bool)GetValue(IsUploadedProperty);
        set => SetValue(IsUploadedProperty, value);
    }

    public static readonly BindableProperty IsUploadedProperty =
        BindableProperty.Create(
            nameof(IsUploaded),
            typeof(bool),
            typeof(FileUploadView),
            false,
            propertyChanged: OnIsUploadedChanged);

    private static void OnIsUploadedChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateIsUploaded();
    }

    private void UpdateIsUploaded()
    {
        if (IsUploaded)
        {
            StatusLabel.Text = "آپلود شده";
            StatusLabel.TextColor = Colors.Green;
        }
        else if (HasFile)
        {
            StatusLabel.Text = "آماده ارسال";
            StatusLabel.TextColor = Colors.DarkOrange;
        }
        else
        {
            StatusLabel.Text = string.Empty;
        }

        StatusLabel.IsVisible = HasFile || IsUploaded;
    }

    #endregion

    #region IsBusy

    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    public static readonly BindableProperty IsBusyProperty =
        BindableProperty.Create(
            nameof(IsBusy),
            typeof(bool),
            typeof(FileUploadView),
            false,
            propertyChanged: OnIsBusyChanged);

    private static void OnIsBusyChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateIsBusy();
    }

    private void UpdateIsBusy()
    {
        LoadingIndicator.IsVisible = IsBusy;
        LoadingIndicator.IsRunning = IsBusy;

        // محتوای اصلی همیشه قابل نمایش باقی می‌ماند.
        MainContent.IsVisible = true;

        // با تغییر وضعیت مشغول بودن، نمایش علامت + و اطلاعات فایل
        // مجدداً محاسبه می‌شود.
        UpdateHasFile();
    }

    #endregion

    #region ErrorMessage

    public string ErrorMessage
    {
        get => (string)GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    public static readonly BindableProperty ErrorMessageProperty =
        BindableProperty.Create(
            nameof(ErrorMessage),
            typeof(string),
            typeof(FileUploadView),
            string.Empty,
            propertyChanged: OnErrorMessageChanged);

    private static void OnErrorMessageChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is FileUploadView control)
            control.UpdateErrorMessage();
    }

    private void UpdateErrorMessage()
    {
        ErrorLabel.Text = ErrorMessage;
        ErrorLabel.IsVisible = !string.IsNullOrWhiteSpace(ErrorMessage);
    }

    #endregion

    #region Events

    private void Upload_Tapped(object? sender, TappedEventArgs e)
    {
        Tapped?.Invoke(this, EventArgs.Empty);

        ExecuteCommand(Command, CommandParameter);
    }

    private void RemoveButton_Clicked(object? sender, EventArgs e)
    {
        RemoveRequested?.Invoke(this, EventArgs.Empty);

        if (RemoveCommand is not null)
        {
            ExecuteCommand(RemoveCommand, RemoveCommandParameter);
            return;
        }

        Clear();
    }

    private void PreviewButton_Clicked(object? sender, EventArgs e)
    {
        PreviewRequested?.Invoke(this, EventArgs.Empty);

        ExecuteCommand(PreviewCommand, PreviewCommandParameter);
    }

    private static void ExecuteCommand(
        ICommand? command,
        object? parameter)
    {
        if (command?.CanExecute(parameter) == true)
            command.Execute(parameter);
    }

    #endregion

    #region File Operations

    public void SetFile(
        FileResult file,
        ImageSource? previewSource = null,
        string? fileSizeText = null,
        string? fileTypeText = null)
    {
        File = file;
        FileName = file.FileName;
        PreviewSource = previewSource;
        FileSizeText = fileSizeText ?? string.Empty;
        FileTypeText = fileTypeText ?? "فایل";
        HasFile = true;
        IsUploaded = false;
        ClearError();
    }

    public void Clear()
    {
        File = null;
        FileName = string.Empty;
        FileSizeText = string.Empty;
        PreviewSource = null;
        FileTypeText = "فایل";
        HasFile = false;
        IsUploaded = false;

        ClearError();
    }

    #endregion

    #region Error

    public void ShowError(string message)
    {
        ErrorMessage = message;
    }

    public void ClearError()
    {
        ErrorMessage = string.Empty;
    }

    #endregion
}
