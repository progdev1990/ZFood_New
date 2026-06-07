namespace Core.Entities
{
    public class SmsTemplate
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string TemplateText { get; set; }
        public bool IsActive { get; set; }
    }
}
