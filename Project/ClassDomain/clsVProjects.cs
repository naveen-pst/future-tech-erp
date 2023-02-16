using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace eTrans.ClassDomain
{
    class clsVProjects
    {
        public int Id;
        public string ProjectName;
        public string ProjectDescription;
        
        public int CustId;
        public int CompanyId;
        public int CreatedBy;
        public DateTime CreatedOn;
        public int ModifiedBy;
        public DateTime ModifiedOn;
    }
}
