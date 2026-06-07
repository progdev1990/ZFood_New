using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public class CompleteProfileRequestDto
    {
        public int RegistrationId { get; set; }
        // این فیلدها از روی خود کاربری که لاگین کرده خونده میشه (جهت اطمینان)، 
        // اما می‌تونیم دیتای اضافی هم بگیریم.
        public List<CompanionDto> Companions { get; set; }
    }

    public class CompanionDto
    {
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
