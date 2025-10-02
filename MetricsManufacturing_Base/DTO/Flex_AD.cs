using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.DTO
{
    public class Flex_AD
    {
        public string sam_name { get; set; }
        public string email { get; set; }
        public string user_name { get; set; }
        public string site { get; set; }
        public string job_title { get; set; }
        public string country { get; set; }
        public string wd_number { get; set; }
        public bool check_pwd { get; set; }
        public bool pwd_ok { get; set; }
        public bool is_duplicated { get; set; }
        public int client_id { get; set; }
        public long gestor_id { get; set; }

        public Flex_AD get_user(string user_ref_name, string pwd = null)
        {
            using (var ctx = new PrincipalContext(ContextType.Domain, "americas.ad.flextronics.com"))
            {
                UserPrincipal ad_user = UserPrincipal.FindByIdentity(ctx, user_ref_name.ToLower().Trim());

                if (ad_user != null)
                {
                    Flex_AD user_to_return = new Flex_AD();

                    if (pwd == null)
                    {
                        user_to_return.check_pwd = false;
                        user_to_return.pwd_ok = false;
                        user_to_return.is_duplicated = get_user_list(ad_user.DisplayName).Count() > 1;
                    }
                    else
                    {
                        user_to_return.check_pwd = true;
                        user_to_return.pwd_ok = ctx.ValidateCredentials(ad_user.SamAccountName.ToLower().Trim(), pwd, ContextOptions.Negotiate);
                        user_to_return.is_duplicated = false;
                    }

                    DirectoryEntry directoryEntry = ad_user.GetUnderlyingObject() as DirectoryEntry;
                    user_to_return.email = ad_user.EmailAddress;
                    user_to_return.sam_name = ad_user.SamAccountName.ToLower();
                    user_to_return.user_name = ad_user.DisplayName.ToUpper();
                    user_to_return.site = directoryEntry.Properties["l"].Value.ToString().Trim().ToUpper();
                    user_to_return.job_title = directoryEntry.Properties["personalTitle"].Value.ToString().Trim();
                    user_to_return.country = directoryEntry.Properties["co"].Value.ToString().ToUpper().Trim();
                    user_to_return.wd_number = directoryEntry.Properties["employeeNumber"].Value.ToString().ToUpper().Trim();

                    return user_to_return;
                }
                else
                {
                    return null;
                }
            }
        }

        public List<Flex_AD> get_user_list(string user_ref_name)
        {
            using (var ctx = new PrincipalContext(ContextType.Domain, "americas.ad.flextronics.com"))
            {
                UserPrincipal userPrin = new UserPrincipal(ctx);
                userPrin.DisplayName = user_ref_name + "*";
                PrincipalSearcher searcher = new PrincipalSearcher();
                searcher.QueryFilter = userPrin;
                var results = searcher.FindAll().Where(w => w.DistinguishedName.Contains("OU=BR,DC=americas") && !w.DisplayName.ToUpper().Contains("TERMINATED")).Take(30).ToList();

                List<Flex_AD> lst_users = new List<Flex_AD>();

                foreach (UserPrincipal item in results)
                {
                    DirectoryEntry directoryEntry = item.GetUnderlyingObject() as DirectoryEntry;

                    var email = item.EmailAddress;
                    var sam_name = item.SamAccountName.ToLower();
                    var user_name = item.DisplayName.ToUpper();
                    var site = directoryEntry.Properties["l"].Value == null ? null : directoryEntry.Properties["l"].Value.ToString().Trim().ToUpper();
                    var job_title = directoryEntry.Properties["personalTitle"].Value == null ? null : directoryEntry.Properties["personalTitle"].Value.ToString().Trim();
                    var country = directoryEntry.Properties["co"].Value == null ? null : directoryEntry.Properties["co"].Value.ToString().ToUpper().Trim();
                    var wd_number = directoryEntry.Properties["employeeNumber"].Value == null ? null : directoryEntry.Properties["employeeNumber"].Value.ToString().ToUpper().Trim();

                    if (email != null && sam_name != null && site != null && job_title != null && country != null)
                    {
                        Flex_AD user_to_return = new Flex_AD();
                        user_to_return.email = email;
                        user_to_return.sam_name = sam_name;
                        user_to_return.user_name = user_name;
                        user_to_return.site = site;
                        user_to_return.job_title = job_title;
                        user_to_return.country = country;
                        user_to_return.wd_number = wd_number;

                        lst_users.Add(user_to_return);
                    }
                }

                return lst_users;
            }
        }

        public Flex_AD get_user_by_id(string user_sam_name)
        {
            using (var ctx = new PrincipalContext(ContextType.Domain, "americas.ad.flextronics.com"))
            {
                UserPrincipal userPrin = new UserPrincipal(ctx);
                userPrin.EmployeeId = "Workday889075";

                PrincipalSearcher searcher = new PrincipalSearcher();
                searcher.QueryFilter = userPrin;
                var results = searcher.FindAll().Where(w => w.DistinguishedName.Contains("OU=BR,DC=americas") && !w.DisplayName.ToUpper().Contains("TERMINATED")).Take(30).ToList();

                List<Flex_AD> lst_users = new List<Flex_AD>();
                foreach (UserPrincipal item in results)
                {
                    DirectoryEntry directoryEntry = item.GetUnderlyingObject() as DirectoryEntry;

                    var email = item.EmailAddress;
                    var sam_name = item.SamAccountName.ToLower();
                    var user_name = item.DisplayName.ToUpper();
                    var site = directoryEntry.Properties["l"].Value == null ? null : directoryEntry.Properties["l"].Value.ToString().Trim().ToUpper();
                    var job_title = directoryEntry.Properties["personalTitle"].Value == null ? null : directoryEntry.Properties["personalTitle"].Value.ToString().Trim();
                    var country = directoryEntry.Properties["co"].Value == null ? null : directoryEntry.Properties["co"].Value.ToString().ToUpper().Trim();
                    var wd_number = directoryEntry.Properties["employeeNumber"].Value == null ? null : directoryEntry.Properties["employeeNumber"].Value.ToString().ToUpper().Trim();

                    if (email != null && sam_name != null && site != null && job_title != null && country != null)
                    {
                        Flex_AD user_to_return = new Flex_AD();
                        user_to_return.email = email;
                        user_to_return.sam_name = sam_name;
                        user_to_return.user_name = user_name;
                        user_to_return.site = site;
                        user_to_return.job_title = job_title;
                        user_to_return.country = country;
                        user_to_return.wd_number = wd_number;

                        lst_users.Add(user_to_return);
                    }
                }
                return lst_users.First();
            }
        }
    }
}
