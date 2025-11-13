using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiLanguage.Helper
{
    public static class LanguageManager
    {
        public static string DataModifier(ModifiersActions modifiersAction, Language language, string newFieldValue, string? existData = null)
        {
            List<OutPutDTO> modifiedModel = new List<OutPutDTO>();
            string notmalizeInputs = ModelNormalizer(newFieldValue, language);

            if (!string.IsNullOrWhiteSpace(existData))
            {
                if (IsJson(existData))
                    modifiedModel = JsonConvert.DeserializeObject<List<OutPutDTO>>(existData);
                else
                {
                    OutPutDTO newInput = JsonConvert.DeserializeObject<OutPutDTO>(notmalizeInputs);
                    modifiedModel.Add(newInput);
                }
            }
            if (!string.IsNullOrWhiteSpace(newFieldValue))
            {
                OutPutDTO newInput = JsonConvert.DeserializeObject<OutPutDTO>(notmalizeInputs);
                if (modifiersAction == ModifiersActions.Add)
                    modifiedModel.Add(newInput);
                else if (modifiersAction == ModifiersActions.Update)
                {
                    if (!string.IsNullOrWhiteSpace(newFieldValue))
                    {
                        var findItem = modifiedModel.Where(w => w.language == language).FirstOrDefault();
                        if (findItem != null)
                        {
                            findItem.data = newInput.data;
                            modifiedModel.Where(w => w.language == newInput.language).First().data = findItem.data;
                            modifiedModel.Where(w => w.language == newInput.language).First().language = findItem.language;
                        }
                        else
                        {
                            modifiedModel.Add(new OutPutDTO
                            {
                                language = newInput.language,
                                data = newInput.data
                            });
                        }
                    }
                }
                string FinalResult = string.Empty;
                if (modifiedModel.Count > 0)
                    FinalResult = JsonConvert.SerializeObject(modifiedModel);

                var FieldValuee = JsonConvert.DeserializeObject<List<OutPutDTO>>(FinalResult);

                return FinalResult;
            }
            else
                return null;

        }


        public static bool IsJson(string jsonString)
        {
            if (string.IsNullOrWhiteSpace(jsonString))
                return false;

            jsonString = jsonString.Trim();

            try
            {
                var token = JToken.Parse(jsonString);
                return true;
            }
            catch (JsonReaderException)
            {
                return false;
            }
        }

        public static string ModelNormalizer(string fieldValue, Language Language)
        {
            OutPutDTO normalFormat = new OutPutDTO
            {
                language = Language,
                data = fieldValue
            };

            return JsonConvert.SerializeObject(normalFormat);
        }
        public static OutPutDTO? FilterByLanguage(string JsonData, Language Language)
        {

            try
            {
                var FieldValuee = JsonConvert.DeserializeObject<List<OutPutDTO>>(JsonData);
                var list = FieldValuee.Where(w => w.language == Language);
                var filteList = list.FirstOrDefault();
                if (filteList == null)
                {
                    return new OutPutDTO
                    {
                        data = "",
                        language = Language.Unknown,
                    };
                }
                else
                    return filteList;
            }
            catch (Exception ex)
            {
                return new OutPutDTO
                {
                    data = "",
                    language = Language.Unknown,
                };
            }
        }
        public static string TryGetValueByLanguage(string JsonData, Language Language)
        {
            var data = FilterByLanguage(JsonData, Language);
            if (data == null)
            {
                return "";
            }
            return data.data;
        }
    }
}
