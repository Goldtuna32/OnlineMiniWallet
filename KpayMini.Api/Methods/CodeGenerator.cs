namespace KpayMini.Api.Methods
{
    public class CodeGenerator
    {
        private readonly Random _random = new Random();

        public List<string> GenerateCode()
        {
            var uniqueCodes = new HashSet<string>();

            int lengthCode = 5;

            for (int i = 0; i < lengthCode; i++)
            {
                string code;
                do
                {
                    code = _random.Next(100000, 999999).ToString();
                } while (!uniqueCodes.Add(code));
            }
            return uniqueCodes.ToList();
        }
    }
}
