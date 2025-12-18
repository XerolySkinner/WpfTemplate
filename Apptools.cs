using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static Ramitta.lib.HttpHelper;
using static Ramitta.lib.Basic;
using static Ramitta.winDataGrid;
using System.Reflection;
using Newtonsoft.Json;

namespace WpfTemplate
{
    public static class Apptools
    {
        public const string ProjectName = "$projectname$";
        public const string ShelterServer = "lan.xerolyshelter.top";
        public const string apiShelterServer = "http://api.xerolyshelter.top:5000";

        public static async void spyinfo(object infomation)
        {
            // 创建一个匿名对象
            var jsonObject = new
            {
                软件名字 = ProjectName,
                软件版本 = Assembly.GetExecutingAssembly().GetName().Version,
                计算机名字 = Environment.MachineName,
                操作详情 = infomation is string ?
                    (string)infomation :
                    JsonConvert.SerializeObject(infomation, Formatting.Indented)
            };
            try
            {
                await SendHttpPostAsync(apiShelterServer + "/Spyeye/report", JsonConvert.SerializeObject(jsonObject));
            }
            catch (Exception ex)
            {
                //throw;
            }
        }
    }
}
