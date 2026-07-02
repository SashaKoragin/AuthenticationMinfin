using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelDataContext.DirectoryModel
{
    public class DirectoryModel
    {
        public static class AllDirectory
        {
            /// <summary>
            /// Справочник модель валидации
            /// </summary>
            public static List<string> _ModelValidation = new List<string>
            { 
                "КТ", 
                "КТ (прогнозные)", 
                "КТ объекта результата", 
                "КТ объекта результата (прогнозные)", 
                "Объект результата", 
                "Значение результата", 
                "Результат"
            };

            /// <summary>
            /// Справочник видов документа
            /// </summary>
            public static List<DirectoryVidDocuments> _ArrayViewDocument = new List<DirectoryVidDocuments> 
            { 
                new DirectoryVidDocuments() { Id = 0, Name = "", PpNumber = 0}, 
                new DirectoryVidDocuments() { Id = 8, Name = "Письмо служебное", PpNumber = 8}, 
                new DirectoryVidDocuments() { Id = 18018024004, Name = "Протокол", PpNumber = 71}, 
                new DirectoryVidDocuments() { Id = 18018024014, Name = "Приказ", PpNumber = 81}, 
                new DirectoryVidDocuments() { Id = 16, Name = "План-график закупок", PpNumber = 16}, 
                new DirectoryVidDocuments() { Id = 17, Name = "Сведения о государственном контракте", PpNumber = 17}, 
                new DirectoryVidDocuments() { Id = 27, Name = "Акт приёма-передачи", PpNumber = 26}, 
                new DirectoryVidDocuments() { Id = 48, Name = "Платежное поручение (платежный документ)", PpNumber = 47}, 
                new DirectoryVidDocuments() { Id = 33, Name = "Документ о приёмке товаров, выполненной работы, оказанной услуги, в том числе в электронной форме", PpNumber = 32},
            };
            /// <summary>
            /// Справочник наименовании документа
            /// </summary>
            public static List<DirectoryOrganization> _ArrayTheReceivingBody = new List<DirectoryOrganization> 
            { 
                new DirectoryOrganization() {Id = 0, Name = "", ShortName = "", Inn = "", Kpp = ""}, 
                new DirectoryOrganization() {Id = 37213769920, Name = "ФЕДЕРАЛЬНАЯ НАЛОГОВАЯ СЛУЖБА", ShortName = "ФНС РОССИИ", Inn = "7707329152", Kpp = "770701001"}, 
                new DirectoryOrganization() {Id = 38295177296, Name = "МИНИСТЕРСТВО ФИНАНСОВ РОССИЙСКОЙ ФЕДЕРАЦИИ", ShortName = "МИНФИН РОССИИ", Inn = "7710168360", Kpp = "771001001"}, 
                new DirectoryOrganization() {Id = 38745130448, Name = "МИНИСТЕРСТВО ЮСТИЦИИ РОССИЙСКОЙ ФЕДЕРАЦИИ", ShortName = "МИНЮСТ РОССИИ", Inn = "7707211418", Kpp = "770601001"}, 
                new DirectoryOrganization() {Id = 37281252114, Name = "ПРАВИТЕЛЬСТВО РОССИЙСКОЙ ФЕДЕРАЦИИ", ShortName = "ПРАВИТЕЛЬСТВО РОССИЙСКОЙ ФЕДЕРАЦИИ"}, 
                new DirectoryOrganization() {Id = 8308707141, Name = "ПРЕЗИДЕНТ РОССИЙСКОЙ ФЕДЕРАЦИИ", ShortName = "ПРЕЗИДЕНТ РОССИЙСКОЙ ФЕДЕРАЦИИ"}, 
                new DirectoryOrganization() {Id = 40216203050, Name = "ФЕДЕРАЛЬНОЕ КАЗЕННОЕ УЧРЕЖДЕНИЕ \"НАЛОГ-СЕРВИС\" ФЕДЕРАЛЬНОЙ НАЛОГОВОЙ СЛУЖБЫ (Г. МОСКВА)", ShortName = "ФКУ \"НАЛОГ-СЕРВИС\" ФНС РОССИИ"},
            };
        }

        public class DirectoryVidDocuments
        {
            public long Id { get; set; }

            public string Name { get; set; }

            public int PpNumber { get; set; }


        }
        public class DirectoryOrganization
        {
            public long Id { get; set; }

            public string Name { get; set; }

            public string ShortName { get; set; }

            public string Inn { get; set; }

            public string Kpp { get; set; }
        }
    }
}
