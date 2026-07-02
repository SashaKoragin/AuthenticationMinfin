using AttributeHelperModelXml;
using ModelDataContext.ModelXlsx;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Input;
using static System.Windows.Forms.DialogResult;

namespace ModelDataContext.NewModelXlsx
{

    public class ModelXlsxToModelWeb : BindableBase, IDataErrorInfo
    {
        public ModelXlsxToModelWeb(ObservableCollection<ModelXlsx.ModelXlsx> modelCollectionXlsx)
        {
            var listModel = modelCollectionXlsx.GroupBy(x => new { x.IdTemplate }).Select(modelGroup => 
                new NewModelXlsx()
                {
                    IdTemplate = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).IdTemplate,
                    NameSmall = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).NameSmall,
                    Result = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).Result,
                    NameResult = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).NameResult,
                    Content = modelCollectionXlsx.First(x=>!string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).Content,
                    FactParameter = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).FactParameter,
                    ForecastParameter = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).ForecastParameter,
                    DateExecution = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).DateExecution,
                    ListDetailModelXlsx = modelCollectionXlsx.Where(query => query.IdTemplate == modelGroup.Key.IdTemplate).Select(modelSmall => new DetailModelXlsx()
                    {
                        NameResult = modelCollectionXlsx.First(x => !string.IsNullOrWhiteSpace(x.NameResult) && x.IdTemplate == modelGroup.Key.IdTemplate).NameResult,
                        NumberDocument = modelSmall.NumberDocument,
                        DateDocument = modelSmall.DateDocument,
                        ViewDocument = modelSmall.ViewDocument,
                        ViewVidDocument = modelSmall.ViewVidDocument,
                        TheReceivingBody = modelSmall.TheReceivingBody,
                        TheReceivingOrganization = modelSmall.TheReceivingOrganization,
                        Name = modelSmall.Name,
                        Link = modelSmall.Link,
                        Files = modelSmall.Files
                    }).ToList()
                }).ToList();
            foreach (var newModelXlsx in listModel)
            {
                AllModelXlsx.Add(newModelXlsx);
            }
        }

        private ObservableCollection<NewModelXlsx> _allModelXlsx = new();
        private NewModelXlsx _selectModel;
        public ObservableCollection<NewModelXlsx> AllModelXlsx
        {
            get { return _allModelXlsx; }
            set
            {
                _allModelXlsx = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// Выбор модели
        /// </summary>
        public NewModelXlsx SelectModel
        {
            get { return _selectModel; }
            set
            {
                _selectModel = value;
                RaisePropertyChanged();
            }
        }

        public string this[string columnName]
        {
            get { return ValidateErrs(columnName); }
        }

        public string Error { get; set; }

        private bool IsValid { get; set; } = true;

        public bool IsValidation()
        {
            IsValid = false;
            RaisePropertyChanged("AllModelXlsx");
            IsValid = String.IsNullOrEmpty(Error);
            return IsValid;
        }

        private string ValidateErrs(string columnName)
        {
            Error = null;
            if (!IsValid)
                switch (columnName)
                {
                    case "AllModelXlsx":
                        if (AllModelXlsx.Count <= 0)
                        { Error = "Не подгружен пользовательский шаблон!!!"; break; }

                        foreach (var modelXlsx in AllModelXlsx)
                        {
                            if (!modelXlsx.IsValidation())
                            {
                                if (Error != null)
                                {
                                    Error = modelXlsx.Error;
                                    break;
                                }
                            }

                            foreach (var detailModelXlsx in modelXlsx.ListDetailModelXlsx)
                            {
                                if (!detailModelXlsx.IsValidation())
                                {
                                    if (Error != null)
                                    {
                                        Error = detailModelXlsx.Error;
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                }
            return Error;
        }
    }


    public class NewModelXlsx : BindableBase, IDataErrorInfo
    {

        private List<DetailModelXlsx> _listDetailModelXlsx;
        private DetailModelXlsx _selectModelDetail;
        private string _idTemplate = null!;
        private string _nameSmall = null!;
        private string _result = null!;
        private string _content = null!;
        private string _nameResult = null!;       //Справочник ?
        private string _factParameter = null!;    //Пока оставим строкой
        private string _forecastParameter = null!; //Пока оставим строкой
        private DateTime? _dateExecution;

        public List<DetailModelXlsx> ListDetailModelXlsx
        {
            get { return _listDetailModelXlsx; }
            set
            {
                _listDetailModelXlsx = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// Выбор модели
        /// </summary>
        public DetailModelXlsx SelectModelDetail
        {
            get { return _selectModelDetail; }
            set
            {
                _selectModelDetail = value;
                RaisePropertyChanged();
            }
        }

        public string IdTemplate
        {
            get { return _idTemplate; }
            set
            {
                _idTemplate = value;
                RaisePropertyChanged();
            }
        }
        public string NameSmall
        {
            get { return _nameSmall; }
            set
            {
                _nameSmall = value;
                RaisePropertyChanged();
            }
        }
        public string Result
        {
            get { return _result; }
            set
            {
                _result = value;
                RaisePropertyChanged();
            }
        }

        public string NameResult
        {
            get { return _nameResult; }
            set
            {
                _nameResult = value;
                RaisePropertyChanged();
            }
        }
        public string Content
        {
            get { return _content; }
            set
            {
                _content = value;
                RaisePropertyChanged();
            }

        }
        public string FactParameter
        {
            get { return _factParameter; }
            set
            {
                _factParameter = value;
                RaisePropertyChanged();
            }
        }
        public string ForecastParameter
        {
            get { return _forecastParameter; }
            set
            {
                _forecastParameter = value;
                RaisePropertyChanged();
            }
        }
        public DateTime? DateExecution
        {
            get { return _dateExecution; }
            set
            {
                _dateExecution = value;
                RaisePropertyChanged();
            }
        }
        public string this[string columnName]
        {
            get { return ValidateErrs(columnName); }
        }

        public string Error { get; set; } = null!;

        private bool IsValid { get; set; } = true;

        public bool IsValidation()
        {
            IsValid = false;
            RaisePropertyChanged($"IdTemplate");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"NameResult");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"FactParameter");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"ForecastParameter");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"DateExecution");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"ListDetailModelXlsx");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            return IsValid;
        }

        private string ValidateErrs(string columnName)
        {
            Error = null;
            if (!IsValid)
                switch (columnName)
                {
                    case "IdTemplate":
                        if (IdTemplate != null)
                        {
                            if (!Regex.IsMatch(IdTemplate, @"^\d+$"))
                            { Error = "Строка не является числом!!!"; }
                        }
                        else
                        { Error = "Ун шаблона не может быть равно NULL!!!"; }
                        break;
                    case "NameResult":
                        if (string.IsNullOrWhiteSpace(NameResult))
                        { Error = "Составляющие результата  не может быть равно NULL!!!"; }

                        if (DirectoryModel.DirectoryModel.AllDirectory._ModelValidation.All(model => model != NameResult))
                        {
                            Error = "Наименование результата не соответствует справочнику ТЗ!";
                        }
                        break;
                    case "FactParameter":
                        if (NameResult != "Результат")
                        {
                            switch (FactParameter)
                            {
                                case "0":
                                    break;
                                case "1":
                                    break;
                                case "2":
                                    break;
                                default:
                                    {
                                        Error = "Фактический параметр должен быть равен (0,1,2)";
                                        break;
                                    }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(FactParameter))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "ForecastParameter":  //Надо разбираться
                        if (NameResult != "Результат")
                        {
                            if (NameResult == "КТ" | NameResult == "КТ объекта результата" | NameResult == "КТ (прогнозные)" | NameResult == "КТ объекта результата (прогнозные)")
                            {
                                if (!string.IsNullOrWhiteSpace(ForecastParameter))
                                { Error = "У этой модели не может быть параметра"; }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(ForecastParameter))
                                { break; }
                                { Error = "Прогнозное значение не может быть равно NULL!!!"; }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(ForecastParameter))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "DateExecution": //Тоже нужны комментарии по дате
                        if (NameResult != "Результат")
                        {
                            if (DateExecution == null)
                            { Error = "Дата исполнения не может быть равно NULL!!!"; }
                        }
                        else
                        {
                            if (DateExecution != null)
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "ListDetailModelXlsx":
                        foreach (var detailModelXlsx in ListDetailModelXlsx)
                        {
                            if (!detailModelXlsx.IsValidation())
                            {
                                if (Error != null)
                                {
                                    Error = detailModelXlsx.Error;
                                    break;
                                }
                            }
                        }
                        break;
                }
            return Error;

        }
    }


    public class DetailModelXlsx : BindableBase, IDataErrorInfo
    {
        public ICommand OpenFileDialogCommand { get; }

        public ICommand ClearAllFileCommand { get; }

        public DetailModelXlsx()
        {
            OpenFileDialogCommand = new DelegateCommand<DetailModelXlsx>(AddFile);
            ClearAllFileCommand = new DelegateCommand<DetailModelXlsx>(ClearAllFile);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterModel">Параметры модели</param>
        public void AddFile(DetailModelXlsx parameterModel)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog { Multiselect = true, Filter = "Типы файлов | *.docx; *.doc; *.pdf; *.odt" };
            if (openFileDialog.ShowDialog() == OK)
            {
                var files = openFileDialog.FileNames.Select(name => new FileInfo(name)).ToArray();
                foreach (var fileInfo in files)
                {
                    if (parameterModel.Files.All(x => x.NameFile != fileInfo.Name))
                        parameterModel.Files.Add(new ModelFile() { NameFile = fileInfo.Name, FullPath = fileInfo.FullName, Icon = Icon.ExtractAssociatedIcon(fileInfo.FullName), MimeFile = MimeTypes.GetMimeType(fileInfo.FullName), File = File.ReadAllBytes(fileInfo.FullName) });
                }
                parameterModel.IsValidation();
            }
        }
        /// <summary>
        /// Команда очистить файлы
        /// </summary>
        /// <param name="parameterMode">Параметры модели</param>
        public void ClearAllFile(DetailModelXlsx parameterMode)
        {
            parameterMode.Files.Clear();
        }

        private string _nameResult = null!;
        private string _numberDocument = null!;
        private DateTime? _dateDocument;
        private string _viewDocument = null!;     //Справочник надо забрать
        private string _theReceivingBody = null!; //Справочник надо забрать
        private DirectoryModel.DirectoryModel.DirectoryVidDocuments _viewVidDocument = null!; //Справочник вид документа
        private DirectoryModel.DirectoryModel.DirectoryOrganization _theReceivingOrganization = null!; //Справочник организаций выбор
        private string _name = null!;
        private string _link = null!;
        private ObservableCollection<ModelFile> _files = [];       //Файлы пока вопрос

        /// <summary>
        /// Справочник видов документа
        /// </summary>
        public List<DirectoryModel.DirectoryModel.DirectoryVidDocuments> ArrayViewDocument
        {
            get { return DirectoryModel.DirectoryModel.AllDirectory._ArrayViewDocument; }
            set
            {
                DirectoryModel.DirectoryModel.AllDirectory._ArrayViewDocument = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// Справочник наименовании документа
        /// </summary>
        public List<DirectoryModel.DirectoryModel.DirectoryOrganization> ArrayTheReceivingBody
        {
            get { return DirectoryModel.DirectoryModel.AllDirectory._ArrayTheReceivingBody; }
            set
            {
                DirectoryModel.DirectoryModel.AllDirectory._ArrayTheReceivingBody = value;
                RaisePropertyChanged();
            }
        }

        public string NameResult
        {
            get { return _nameResult; }
            set
            {
                _nameResult = value;
                RaisePropertyChanged();
            }
        }

        public string NumberDocument
        {
            get { return _numberDocument; }
            set
            {
                _numberDocument = value;
                RaisePropertyChanged();
            }
        }

        public DateTime? DateDocument
        {
            get { return _dateDocument; }
            set
            {
                _dateDocument = value;
                RaisePropertyChanged();
            }
        }

        public string ViewDocument
        {
            get { return _viewDocument; }
            set
            {
                _viewDocument = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// Вид документа
        /// </summary>
        public DirectoryModel.DirectoryModel.DirectoryVidDocuments ViewVidDocument
        {
            get { return _viewVidDocument; }
            set
            {
                _viewVidDocument = value;
                RaisePropertyChanged();
            }
        }

        public string TheReceivingBody
        {
            get { return _theReceivingBody; }
            set
            {
                _theReceivingBody = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// Принявший орган (Справочник)
        /// </summary>
        public DirectoryModel.DirectoryModel.DirectoryOrganization TheReceivingOrganization
        {
            get { return _theReceivingOrganization; }
            set
            {
                _theReceivingOrganization = value;
                RaisePropertyChanged();
            }
        }
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                RaisePropertyChanged();
            }
        }
        public string Link
        {
            get { return _link; }
            set
            {
                _link = value;
                RaisePropertyChanged();
            }
        }
        public ObservableCollection<ModelFile> Files
        {
            get { return _files; }
            set
            {
                _files = value;
                RaisePropertyChanged();
            }
        }

        public string this[string columnName]
        {
            get { return ValidateErrs(columnName); }
        }

        public string Error { get; set; } = null!;

        private bool IsValid { get; set; } = true;

        public bool IsValidation()
        {
            IsValid = false;
            RaisePropertyChanged($"NumberDocument");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"DateDocument");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"ViewVidDocument");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"TheReceivingOrganization");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"Name");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"Link");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            RaisePropertyChanged($"Files");
            if (!String.IsNullOrEmpty(Error))
            {
                return IsValid;
            }
            return IsValid;
        }

        private string ValidateErrs(string columnName)
        {
            Error = null;
            if (!IsValid)
                switch (columnName)
                {
                    case "NumberDocument":
                        if (NameResult != "Результат")
                        {
                            if (NameResult != "КТ (прогнозные)" || NameResult != "КТ объекта результата (прогнозные)")
                            {
                                if (!string.IsNullOrWhiteSpace(NumberDocument))
                                { break; }
                                { Error = "Номер документа не может быть равно NULL!!!"; }
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(NumberDocument))
                                { Error = "У этой модели не может быть параметра"; }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(NumberDocument))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "DateDocument":
                        if (NameResult != "Результат")
                        {
                            if (NameResult != "КТ (прогнозные)" || NameResult != "КТ объекта результата (прогнозные)")
                            {
                                if (DateDocument == null)
                                { Error = "Дата документа не может быть равно NULL!!!"; }
                            }
                            else
                            {
                                if (DateDocument != null)
                                { Error = "У этой модели не может быть параметра"; }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(DateDocument?.ToString()))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "ViewVidDocument":
                        if (NameResult != "Результат")
                        {
                            if (NameResult != "КТ (прогнозные)" || NameResult != "КТ объекта результата (прогнозные)")
                            {
                                if (!string.IsNullOrWhiteSpace(ViewVidDocument?.Name))
                                { break; }
                                { Error = " Вид документа не может быть равно NULL!!!"; }
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(ViewVidDocument?.Name))
                                { Error = "У этой модели не может быть параметра"; }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(ViewVidDocument?.Name))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "TheReceivingOrganization":
                        if (NameResult != "Результат")
                        {
                            if (!string.IsNullOrWhiteSpace(TheReceivingOrganization?.ShortName))
                            { break; }
                            { Error = "Принявший орган не может быть равно NULL!!!"; }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(TheReceivingOrganization?.ShortName))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "Name":
                        if (NameResult != "Результат")
                        {
                            if (NameResult != "КТ (прогнозные)" || NameResult != "КТ объекта результата (прогнозные)")
                            {
                                if (!string.IsNullOrWhiteSpace(Name))
                                { break; }
                                { Error = "Наименование не может быть равно NULL!!!"; }
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(Name))
                                { Error = "У этой модели не может быть параметра"; }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(Name))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "Link":
                        if (NameResult != "Результат")
                        {
                            if (NameResult != "КТ (прогнозные)" || NameResult != "КТ объекта результата (прогнозные)")
                            {
                                if (!string.IsNullOrWhiteSpace(Link))
                                { break; }
                                { Error = "Ссылка не может быть равно NULL!!!"; }
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(Link))
                                { Error = "У этой модели не может быть параметра"; }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(Link))
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                    case "Files":
                        if (NameResult != "Результат")
                        {
                            if (Link != null)
                            {
                                break;
                            }
                            if (Files?.Count > 0)
                            {
                                break;
                            }
                            if (Link == null && Files?.Count > 0)
                            {
                                Error = "Файл или ссылка должны быть определены!!!";
                            }
                        }
                        else
                        {
                            if (Files?.Count > 0)
                            { Error = "У этой модели не может быть параметра"; }
                        }
                        break;
                }
            return Error;

        }

    }
}
