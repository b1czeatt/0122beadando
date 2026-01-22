namespace szamnegyes
{
    public partial class MainPage : ContentPage { int[,] table = new int[3, 3]; 
        public MainPage() { InitializeComponent(); RefreshUI(); } 
        void RefreshUI() { C00.Text = table[0, 0].ToString(); C01.Text = table[0, 1].ToString(); C02.Text = table[0, 2].ToString(); C10.Text = table[1, 0].ToString(); C11.Text = table[1, 1].ToString(); C12.Text = table[1, 2].ToString(); C20.Text = table[2, 0].ToString(); C21.Text = table[2, 1].ToString(); C22.Text = table[2, 2].ToString(); } void AddBlock((int r, int c)[] cells) { foreach (var (r, c) in cells) table[r, c]++; RefreshUI(); } 
        void OnA(object sender, EventArgs e) { AddBlock(new[] { (0, 0), (0, 1), (1, 0), (1, 1) }); } 
        void OnB(object sender, EventArgs e) { AddBlock(new[] { (0, 1), (0, 2), (1, 1), (1, 2) }); } 
        void OnC(object sender, EventArgs e) { AddBlock(new[] { (1, 0), (1, 1), (2, 0), (2, 1) }); } 
        void OnD(object sender, EventArgs e) { AddBlock(new[] { (1, 1), (1, 2), (2, 1), (2, 2) }); } 
        void OnReset(object sender, EventArgs e) { table = new int[3, 3]; 
            RefreshUI(); } }
}
