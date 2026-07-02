using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
using WebMinfinV2.AllModelWebMinfin.ModelDirectoryWeb.DirectoryDepartments;
using WebMinfinV2.AllModelWebMinfin.ModelDirectoryWeb.DirectoryNpakinds;
using WebMinfinV2.AllModelWebMinfin.ModelDirectoryWeb.DirectoryWeb;


namespace WebMinfinV2.AuthenticationMinfin
{
    public class PostModelWebMinFin(X509Certificate2 certificate) : WebMinFinAuthorization(certificate)
    {

        /// <summary>
        /// Выгрузка справочника вид
        /// </summary>
        public string DirectoryVid = "{\"operationName\":\"NpakindAutocomplete\",\"variables\":{\"pagination\":{\"limit\":200,\"offset\":0}},\"query\":\"query NpakindAutocomplete($pagination: PaginationInput, $filter: NpakindListFilterInput) {\\n  npakinds {\\n    list(pagination: $pagination, filter: $filter) {\\n      data {\\n        id\\n        name\\n        ppNumber\\n        __typename\\n      }\\n      pagination {\\n        total\\n        left\\n        __typename\\n      }\\n      __typename\\n    }\\n    __typename\\n  }\\n}\\n\"}";
        /// <summary>
        /// Фильтр справочника Организаций
        /// </summary>
        public string DirectoryOrganization = "{\"operationName\":\"DepartmentsListAutocomplete\",\"variables\":{\"pagination\":{\"limit\":{limit},\"offset\":{offset}}},\"query\":\"query DepartmentsListAutocomplete($filter: DepartmentFilterInput, $pagination: PaginationInput) {\\n  departments {\\n    list(filter: $filter, pagination: $pagination) {\\n      data {\\n        id\\n        name\\n        shortName\\n        inn\\n        kpp\\n        deleted\\n        dateEnd\\n        __typename\\n      }\\n      pagination {\\n        left\\n        total\\n        __typename\\n      }\\n      __typename\\n    }\\n    __typename\\n  }\\n}\\n\"}";


        //  /// <summary>
        //  /// Тестовая реализация для Продакшена не нужна
        // /// </summary>
        //public void ReturnModelProject()
        // {
        //     var fullModel = "{\"operationName\":\"DepartamentData\",\"variables\":{\"pagination\":{\"limit\":100,\"offset\":0},\"filter\":{}},\"query\":\"query DepartamentData($pagination: PaginationInput, $filter: DepartmentalProjectListFilterInput) {\\n departmentalProject {\\n list(pagination: $pagination, filter: $filter) {\\n data {\\n id\\n name\\n code\\n started\\n finished\\n dictProjectStageName\\n dictProjectStateName\\n leadOrganizations\\n versionNumber\\n isBlockedToEdit\\n __typename\\n      }\\n pagination {\\n total\\n left\\n __typename\\n      }\\n __typename\\n    }\\n __typename\\n  }\\n}\\n\"}";
        //     //var filterModelProject = "{\"operationName\":\"DepartamentData\",\"variables\":{\"pagination\":{\"limit\":10,\"offset\":0},\"filter\":{\"nameOrCode\":\"34\"}},\"query\":\"query DepartamentData($pagination: PaginationInput, $filter: DepartmentalProjectListFilterInput) {\\n departmentalProject {\\n list(pagination: $pagination, filter: $filter) {\\n data {\\n id\\n name\\n code\\n started\\n finished\\n dictProjectStageName\\n dictProjectStateName\\n leadOrganizations\\n versionNumber\\n isBlockedToEdit\\n __typename\\n      }\\n pagination {\\n total\\n left\\n __typename\\n      }\\n __typename\\n    }\\n __typename\\n  }\\n}\\n\"}";
        //     var project = ReturnModelPostMinfin<FullResponseWeb<GlobalModelWeb<List<AllProject>>>>(fullModel).Result;
        //     var codeSelect = project.data.departmentalProject.list.data.FirstOrDefault(projectSel => projectSel.code == "39315");
        //     var filterCardProject = "{\"operationName\":\"DepartmentalProjectCardTabs\",\"variables\":{\"id\":" + codeSelect.id + "},\"query\":\"query DepartmentalProjectCardTabs($id: Long!) {\\n departmentalProject {\\n card(id: $id) {\\n id\\n name\\n started\\n finished\\n projectCode\\n isBlockedToEdit\\n isBlockedToCreateEdition\\n dictProjectStateName\\n versions {\\n id\\n versionNumber\\n number\\n actualityPeriod\\n projectId\\n versionIsActual\\n editions {\\n id\\n changeDate\\n changeSetNumber\\n createAuthor\\n createDate\\n name\\n projectId\\n kind {\\n id\\n name\\n shortName\\n __typename\\n          }\\n budgetCycle {\\n id\\n name\\n startYear\\n __typename\\n          }\\n createType\\n __typename\\n        }\\n budgetCycle {\\n id\\n name\\n startYear\\n __typename\\n        }\\n archivedEditions {\\n id\\n changeDate\\n changeSetNumber\\n archiveAuthorName\\n archiveDate\\n name\\n projectId\\n kind {\\n id\\n name\\n shortName\\n __typename\\n          }\\n createType\\n __typename\\n        }\\n createType\\n __typename\\n      }\\n versionNumber\\n versionId\\n isVersion\\n changeSetKindId\\n isCanSyncResultsWithEsr\\n isPrimaryVersion\\n allowedTabs\\n budgetCycle {\\n id\\n name\\n startYear\\n __typename\\n      }\\n editYears\\n nationalDevelopmentYears\\n __typename\\n    }\\n __typename\\n  }\\n}\\n\"}";
        //     //  var filterReplace = string.Format(filterCardProject, codeSelect.id);
        //     var projectCard = ReturnModelPostMinfin<FullResponseWeb<GlobalModelWeb<List<Versions>>>>(filterCardProject);
        //
        // }

        /// <summary>
        /// Выгрузить справочник Вид но для этого должна быть открыта сеcсия
        /// </summary>
        public void DownloadDirectoryVid()
        {
            DirectoryWeb<DirectoryNpakinds> resultDirectoryVid = ReturnModelPostMinfin<DirectoryWeb<DirectoryNpakinds>>(DirectoryVid).Result;
            XmlSerializer writer = new XmlSerializer(typeof(DirectoryWeb<DirectoryNpakinds>));
            FileStream file = File.Create("C:\\Test\\DirectoryVid.xml");
            writer.Serialize(file, resultDirectoryVid);
            file.Close();
            file.Dispose();
        }

        /// <summary>
        /// Выгрузить справочник Организаций  но для этого должна быть открыта сеcсия
        /// </summary>
        public void DownloadDirectoryOrganization()
        {
            int limitMax = 500000;
            var offset = 0;
            var resultOrganization = new DirectoryWeb<DirectoryDepartments>
            {
                data = new DirectoryDepartments
                {
                    departments = new departments
                    {
                        list = new AllModelWebMinfin.ModelDirectoryWeb.DirectoryDepartments.list()
                        {
                            data = []
                        }
                    }
                }
            };
            while (limitMax >= offset)
            {
                var filterOrganization = DirectoryOrganization.Replace("{limit}", 100000.ToString()).Replace("{offset}", offset.ToString());
                var model = ReturnModelPostMinfin<DirectoryWeb<DirectoryDepartments>>(filterOrganization).Result;
                resultOrganization.data.departments.list.data.AddRange(model.data.departments.list.data);
                offset += 100000;
            }
            XmlSerializer writer = new XmlSerializer(typeof(DirectoryWeb<DirectoryDepartments>));
            FileStream file = File.Create("C:\\Test\\DirectoryOrganization.xml");
            writer.Serialize(file, resultOrganization);
            file.Close();
            file.Dispose();
        }
    }
}


