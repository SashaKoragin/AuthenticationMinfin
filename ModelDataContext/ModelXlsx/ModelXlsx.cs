using AttributeHelperModelXml;
using System.Collections.ObjectModel;

namespace ModelDataContext.ModelXlsx
{
    public class ModelXlsx
    {
        private string _idTemplate = null!;
        private string _nameSmall = null!;
        private string _result = null!;
        private string _content = null!;
        private string _nameResult = null!;       //Справочник ?
        private string _factParameter = null!;    //Пока оставим строкой
        private string _forecastParameter = null!; //Пока оставим строкой
        private DateTime? _dateExecution;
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
            get => DirectoryModel.DirectoryModel.AllDirectory._ArrayViewDocument;
            set => DirectoryModel.DirectoryModel.AllDirectory._ArrayViewDocument = value;
        }
        /// <summary>
        /// Справочник наименовании документа
        /// </summary>
        public List<DirectoryModel.DirectoryModel.DirectoryOrganization> ArrayTheReceivingBody
        {
            get => DirectoryModel.DirectoryModel.AllDirectory._ArrayTheReceivingBody;
            set => DirectoryModel.DirectoryModel.AllDirectory._ArrayTheReceivingBody = value;
        }
        /// <summary>
        /// Ун шаблона
        /// </summary>
        [DataNames("№ п/п","\u2116 п/п")]
        public string IdTemplate
        {
            get => _idTemplate;
            set => _idTemplate = value;
        }
        [DataNames("Краткое наименование (для удобства в работе - в ЭБ данного наименования нет)")]
        public string NameSmall
        {
            get => _nameSmall;
            set => _nameSmall = value;
        }
        
        [DataNames("Результат")]
        public string Result
        {
            get => _result;
            set => _result = value;
        }

        /// <summary>
        /// Составляющие результата ВП ВПЦТ в ЭБ
        /// </summary>
        [DataNames("Составляющие результата ВП ВПЦТ в ЭБ","Составляющие результата \r\nВП ВПЦТ в ЭБ")]
        public string NameResult
        {
            get => _nameResult;
            set => _nameResult = value;
        }
        /// <summary>
        /// Содержание
        /// </summary>
        [DataNames("Содержание")]
        public string Content
        {
            get => _content;
            set => _content = value;
        }
        /// <summary>
        /// Фактическое значение на конец отчетного периода
        /// </summary>
        [DataNames("Фактическое значение на конец отчетного периода")]
        public string FactParameter
        {
            get => _factParameter;
            set => _factParameter = value;
        }
        /// <summary>
        /// Прогнозное значение на конец текущего года
        /// </summary>
        [DataNames("Прогнозное значение на конец текущего года")]
        public string ForecastParameter
        {
            get => _forecastParameter;
            set => _forecastParameter = value;
        }
        /// <summary>
        /// Дата исполнения
        /// </summary>
        [DataNames("Дата исполнения")]
        public DateTime? DateExecution
        {
            get => _dateExecution;
            set => _dateExecution = value;
        }
        /// <summary>
        /// Номер документа
        /// </summary>
        [DataNames("Номер документа")]
        public string NumberDocument
        {
            get => _numberDocument;
            set => _numberDocument = value;
        }
        /// <summary>
        /// Дата документа
        /// </summary>
        [DataNames("Дата документа")]
        public DateTime? DateDocument
        {
            get => _dateDocument;
            set => _dateDocument = value;
        }
        /// <summary>
        /// Вид
        /// </summary>
        [DataNames("Вид", "Вид (из Справочника)")]
        public string ViewDocument
        {
            get => _viewDocument;
            set
            {
                _viewDocument = value;
                ViewVidDocument = ArrayViewDocument.FirstOrDefault(x => x.Name.ToLower() == _viewDocument.ToLower());
            }
        }
        /// <summary>
        /// Вид документа
        /// </summary>
        public DirectoryModel.DirectoryModel.DirectoryVidDocuments ViewVidDocument
        {
            get => _viewVidDocument;
            set => _viewVidDocument = value;
        }
        /// <summary>
        /// Принявший орган (Справочник)
        /// </summary>
        [DataNames("Принявший орган", "Принявший орган (из Справочника)")]
        public string TheReceivingBody
        {
            get => _theReceivingBody;
            set
            {
                _theReceivingBody = value;
                TheReceivingOrganization = ArrayTheReceivingBody.FirstOrDefault(x => x.ShortName.ToLower() == _theReceivingBody.ToLower() || x.Name.ToLower() == _theReceivingBody.ToLower());
            }
        }

        /// <summary>
        /// Принявший орган (Справочник)
        /// </summary>
        public DirectoryModel.DirectoryModel.DirectoryOrganization TheReceivingOrganization
        {
            get => _theReceivingOrganization;
            set => _theReceivingOrganization = value;
        }
        /// <summary>
        /// Наименование
        /// </summary>
        [DataNames("Наименование")]
        public string Name
        {
            get => _name;
            set => _name = value;
        }
        /// <summary>
        /// Ссылка
        /// </summary>
        [DataNames("Ссылка")]
        public string Link
        {
            get => _link;
            set => _link = value;
        }
        /// <summary>
        /// Файлы
        /// </summary>
        [DataNames("Файл")]
        public ObservableCollection<ModelFile> Files
        {
            get => _files;
            set => _files = value;
        }

    }
}
