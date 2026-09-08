namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;
        // Numbers used by older two-variable layout (kept for compatibility)
        int iLB4 = 0;

        // Result to be compared with user's answer
        float fR = 0.0f;
        int iAcertouCount = 0;
        int iErrouCount = 0;

        // Current game level (1..100). Default 1 (easy). You can change this
        // from UI later by setting this field before calling GerarJogo().
        int iNivel = 1;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();

            // Initialize level label and start first game
            lbNivel.Text = $"Nível: {iNivel}";
            GerarJogo();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception ex)
            {
               await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            // Compare using a small tolerance because results can be floats
            // (especially when divisions are involved).
            // Se o usuário acertou a resposta...
            if (Math.Abs(fResult - fR) < 0.001f)
            {
                // Incrementa o contador de acertos
                iAcertouCount++;
                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                imR.Source = "win.png";
            }
            // Se o usuário errou a resposta...
            else
            {
                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";
            }

            // Aguarda 2 segundos para o usuário visualizar o resultado
            await Task.Delay(2000);

            // If the user was correct, advance exactly one level (user must
            // pass level by level). Do not allow skipping.
            if (Math.Abs(fResult - fR) < 0.001f)
            {
                if (iNivel < 100)
                {
                    iNivel++;
                    lbNivel.Text = $"Nível: {iNivel}";
                }
                else
                {
                    // Reached max level
                    await DisplayAlert("Parabéns", "Você completou todos os níveis!", "OK");
                }
            }

            imR.Source = "question.png";

            // Gera um novo jogo no nível atual
            GerarJogo();
        }

        public void GerarJogo()
        {
            // Ensure level in valid range
            if (iNivel < 1) iNivel = 1;
            if (iNivel > 100) iNivel = 100; 

            // Easy: levels 1..10 -> 2 variables
            if (iNivel <= 10)
            {
                int a = rand.Next(1, 10);
                int op = rand.Next(1, 5); // 1:+ 2:- 3:* 4:/
                int b = rand.Next(1, 10);

                lb2.Text = op switch
                {
                    1 => "+",
                    2 => "-",
                    3 => "*",
                    _ => "÷",
                };

                lb1.Text = a.ToString();
                lb3.Text = b.ToString();

                fR = ApplyOperator(a, op, b);
            }
            // Medium: levels 11..50 -> 3 variables with different operators
            else if (iNivel <= 50)
            {
                int a = rand.Next(1, 10);
                int b = rand.Next(1, 10);
                int c = rand.Next(1, 10);
                int op1 = rand.Next(1, 5);
                int op2 = rand.Next(1, 5);

                // Build expression string and show in lb1 (clear other labels)
                lb1.Text = $"{a} {OpSymbol(op1)} {b} {OpSymbol(op2)} {c}";
                lb2.Text = string.Empty;
                lb3.Text = string.Empty;

                float res = ApplyOperator(a, op1, b);
                res = ApplyOperator(res, op2, c);
                fR = res;
            }
            // Hard: levels 51..100 -> 4 variables with different operators
            else
            {
                int a = rand.Next(1, 10);
                int b = rand.Next(1, 10);
                int c = rand.Next(1, 10);
                int d = rand.Next(1, 10);
                int op1 = rand.Next(1, 5);
                int op2 = rand.Next(1, 5);
                int op3 = rand.Next(1, 5);

                lb1.Text = $"{a} {OpSymbol(op1)} {b} {OpSymbol(op2)} {c} {OpSymbol(op3)} {d}";
                lb2.Text = string.Empty;
                lb3.Text = string.Empty;

                float res = ApplyOperator(a, op1, b);
                res = ApplyOperator(res, op2, c);
                res = ApplyOperator(res, op3, d);
                fR = res;
            }

            txR.Text = "";
        } // fim função GerarJogo()

        // Apply operator encoded as 1..4 to operands (operands can be floats)
        float ApplyOperator(float x, int op, float y)
        {
            return op switch
            {
                1 => x + y,
                2 => x - y,
                3 => x * y,
                _ => y == 0 ? 0f : x / y,
            };
        }

        string OpSymbol(int op)
        {
            return op switch
            {
                1 => "+",
                2 => "-",
                3 => "*",
                _ => "÷",
            };
        }

        // Slider value changed handler to set the level and regenerate the game
        void sNivel_ValueChanged(object sender, Microsoft.Maui.Controls.ValueChangedEventArgs e)
        {
            iNivel = (int)Math.Round(e.NewValue);
            lbNivel.Text = $"Nível: {iNivel}";
            GerarJogo();
        }


    }
}
