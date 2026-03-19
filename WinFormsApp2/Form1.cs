using System.Media;
namespace WinFormsApp2;

public partial class Form1 : Form

{

    SoundPlayer mujPrehravac = new SoundPlayer();

    public Form1()

    {

        InitializeComponent();

    }

    private void button1_Click(object sender, EventArgs e)

    {
        mujPrehravac.SoundLocation = "fajny bober🤣.wav";
        mujPrehravac.Play();
    }


    private void button2_Click(object sender, EventArgs e)
    {
        mujPrehravac.SoundLocation = "Já Jsem Král Bobru _Dejsi Rohlík.wav";
        mujPrehravac.Play();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        mujPrehravac.SoundLocation = "Pomalu snejksi _ tyrosuvtiktok.wav";
        mujPrehravac.Play();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        mujPrehravac.SoundLocation =
            "Rajcatovo salat 3.0 🍅🤢🤮 czsk fyp memes bizar reditelbizaru viralvideo frantisekreditel.wav";
        mujPrehravac.Play();
    }


}