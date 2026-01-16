using System.Diagnostics;

namespace Rock_Paper_Scissors;

public partial class Form1 : Form
{
    List<string> moves = new List<string>() { "Rock", "Paper", "Scissor" };
    Random rnd = new Random();
    public Form1()
    {
        InitializeComponent();
    }

    void StartGame(string userinput)
    {
        string computerinput = moves[rnd.Next(0, 3)];
        try
        {
            if (easy_btn.Checked == true)
            {
                Easy(userinput);
            }
            else if (medium_btn.Checked == true)
            {
                Medium(userinput, computerinput);
            }
            else if (impossible_btn.Checked == true)
            {
                Impossible(userinput);
            }
            else
            {
                easy_btn.Checked = true;
                medium_btn.Checked = false;
                impossible_btn.Checked = false;
            }
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
        }
    }

    void Easy(string userinput)
    {
        switch (rnd.Next(0, 3))
        {
            case 0:
            case 1:
                label1.Text = "You win!";
                label1.ForeColor = Color.Green;
                switch (userinput)
                { 
                    case "Rock": 
                        icons.Image = Image.FromFile("img/Scissor.png");
                        break;
                    case "Paper":
                        icons.Image = Image.FromFile("img/Rock.png");
                        break;
                    case "Scissor":
                        icons.Image = Image.FromFile("img/Paper.png");
                        break;
                }
                break;
            case 2:
                label1.Text = "You lose!";
                label1.ForeColor = Color.Red;
                switch (userinput)
                { 
                    case "Rock": 
                        icons.Image = Image.FromFile("img/Paper.png");
                        break;
                    case "Paper":
                        icons.Image = Image.FromFile("img/Scissor.png");
                        break;
                    case "Scissor":
                        icons.Image = Image.FromFile("img/Rock.png");
                        break;
                }
                break;
        }
    }
    void Medium(string userinput, string computerinput)
    {
        if (userinput == computerinput)
        {
            label1.Text = "It's a tie!";
            label1.ForeColor = Color.Gray;
        }
        else if (userinput == "Rock" && computerinput == "Scissor" || userinput == "Scissor" && computerinput == "Paper" || userinput == "Paper" && computerinput == "Rock")
        {
            label1.Text = "You win!";
            label1.ForeColor = Color.Green;
        }
        else
        {
            label1.Text = "You lose!";
            label1.ForeColor = Color.Red;
        }
        
        icons.Image = Image.FromFile($"img/{computerinput}.png");
    }
    void Impossible(string userinput)
    {
        int random = rnd.Next(0, 100000);
        if (random == 0)
        {
            label1.Text = "You win!";
            label1.ForeColor = Color.Green;
            switch (userinput)
            { 
                case "Rock": 
                    icons.Image = Image.FromFile("img/Scissor.png");
                    break;
                case "Paper":
                    icons.Image = Image.FromFile("img/Rock.png");
                    break;
                case "Scissor":
                    icons.Image = Image.FromFile("img/Paper.png");
                    break;
            }
        }
        else
        {
            label1.Text = "You lose!";
            label1.ForeColor = Color.Red;
            switch (userinput)
            { 
                case "Rock": 
                    icons.Image = Image.FromFile("img/Paper.png");
                    break;
                case "Paper":
                    icons.Image = Image.FromFile("img/Scissor.png");
                    break;
                case "Scissor":
                    icons.Image = Image.FromFile("img/Rock.png");
                    break;
            }
        }
    }

    private void easy_btn_CheckedChanged(object sender, EventArgs e)
    {
        if (easy_btn.Checked)
        {
            medium_btn.Checked = false;
            impossible_btn.Checked = false;
        }
        else if (!medium_btn.Checked && !impossible_btn.Checked)
        {
            easy_btn.Checked = true;
        }
    }

    private void medium_btn_CheckedChanged(object sender, EventArgs e)
    {
        if (medium_btn.Checked)
        {
            easy_btn.Checked = false;
            impossible_btn.Checked = false;
        }
        else if (!easy_btn.Checked && !impossible_btn.Checked)
        {
            medium_btn.Checked = true;
        }
    }

    private void impossible_btn_CheckedChanged(object sender, EventArgs e)
    {
        if (impossible_btn.Checked)
        {
            easy_btn.Checked = false;
            medium_btn.Checked = false;
        }
        else if (!easy_btn.Checked && !medium_btn.Checked)
        {
            impossible_btn.Checked = true;
        }
    }

    private void rock_Click(object sender, EventArgs e)
    {
        StartGame("Rock");
    }

    private void paper_Click(object sender, EventArgs e)
    {
        StartGame("Paper");
    }

    private void scissor_Click(object sender, EventArgs e)
    {
        StartGame("Scissor");
    }
}