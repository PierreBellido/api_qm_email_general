namespace Api_QuickMetrics_eMail.Entidades
{
    public class Ent_response_email
    {
        private string _id;
        private string _threadId;
        private List<string> _labelIds;

        public string id { get => _id; set => _id = value; }
        public string threadId { get => _threadId; set => _threadId = value; }
        public List<string> labelIds { get => _labelIds; set => _labelIds = value; }
    }

}
