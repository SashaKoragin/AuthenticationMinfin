using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Forms;
using System.Windows.Input;
using AttributeHelperModelXml;
using ModelDataContext.NewModelXlsx;
using Prism.Commands;
using Prism.Mvvm;


namespace ModelDataContext.ModelXlsx
{
    public class CollectionTemplateXlsx : BindableBase
    {
        public ICommand ClearAllModelCommand { get; }

        public CollectionTemplateXlsx()
        {
            ClearAllModelCommand = new DelegateCommand(ClearAllModel);
        }

        private ModelXlsxToModelWeb _webModel;
        private ObservableCollection<ModelXlsx> _modelCollectionXlsx { get; set; } = new ObservableCollection<ModelXlsx>();

        /// <summary>
        /// Справочник наименовании документа
        /// </summary>
        public ObservableCollection<ModelXlsx> ModelCollectionXlsx
        {
            get { return _modelCollectionXlsx; }
            set
            {
                _modelCollectionXlsx = value;
                RaisePropertyChanged();
            }
        }
        /// <summary>
        /// Справочник наименовании документа
        /// </summary>
        public ModelXlsxToModelWeb WebModel
        {
            get { return _webModel; }
            set
            {
                _webModel = value;
                RaisePropertyChanged();
            }
        }




        /// <summary>
        /// Команда очистить файлы
        /// </summary>
        public void ClearAllModel()
        {
            ModelCollectionXlsx.Clear();
            WebModel?.AllModelXlsx?.Clear();
        }

        public void SelectFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog { Multiselect = true, Filter = "Типы файлов | *.xlsx" };
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ClearAllModel();
                var files = openFileDialog.FileNames.Select(name => new FileInfo(name)).ToArray();
                AddModelFile(files.Select(file => file.FullName).ToArray());
            }
        }

        /// <summary>
        /// Добавление файла в модель на ListView
        /// </summary>
        /// <param name="filesPath">Пути к файлам</param>
        public void AddModelFile(string[] filesPath)
        {
            foreach (var file in filesPath)
            {
                FileInfo fileInfo = new FileInfo(file);
                if (fileInfo.Exists && fileInfo.Extension == ".xlsx")
                {
                    try
                    {
                        XlsxToDataTable.XlsxToDataTable xlsxToDataTable = new XlsxToDataTable.XlsxToDataTable();
                        var dataTableXlsx = xlsxToDataTable.GetDateTableXslx(file, "Sheet1");
                        DataNamesMapper<ModelXlsx> mapper = new DataNamesMapper<ModelXlsx>();
                        var arrayModel = mapper.Map(dataTableXlsx).ToArray();
                        foreach (var modelXlsx in arrayModel)
                        {
                            ModelCollectionXlsx.Add(modelXlsx);
                        }

                        WebModel = new ModelXlsxToModelWeb(ModelCollectionXlsx);
                        WebModel.IsValidation();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
    }
}
