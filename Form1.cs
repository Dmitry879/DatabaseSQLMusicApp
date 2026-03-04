namespace DatabaseSQLMusicApp
{
    public partial class Search : Form
    {
        BindingSource albumBindingSource = new BindingSource();
        BindingSource trackBindingSource = new BindingSource();

        List<Album> albums = new List<Album>();

        public Search()
        {
            InitializeComponent();
        }

        private void LoadAlbums_Click(object sender, EventArgs e)
        {

            var albumsDAO = new AlbumsDAO();
            var a1 = new Album
            {
                ID = 1,
                AlbumName = "My first album",
                ArtistName = "Shad Sluiter",
                Year = 2022,
                ImageURL = "Nothing yet",
                Description = "Nothing special"
            };

            var a2 = new Album
            {
                ID = 2,
                AlbumName = "My second album",
                ArtistName = "Shad Sluiter",
                Year = 2022,
                ImageURL = "Nothing yet",
                Description = "Nothing special"
            };

            albumsDAO.albums.Add(a1);
            albumsDAO.albums.Add(a2);

            // Connect the list to the grid view control
            albumBindingSource.DataSource = albumsDAO.GetAllAlbums();

            dataGridView1.DataSource = albumBindingSource;
        }

        private void SearchAlbum_Click(object sender, EventArgs e)
        {
            var albumBindingSource = new BindingSource();

            var albumsDAO = new AlbumsDAO();

            // Connect the list to the grid view control
            albumBindingSource.DataSource = albumsDAO.SearchTitles(textBox1.Text);

            dataGridView1.DataSource = albumBindingSource;

            /*var imagePath = Path.Combine(Application.StartupPath, "Data", "Album Pictures", "The_Beatles_Abbey_Road_album_cover.jpg");

            pictureBox1.Load(imagePath);*/
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;

            // Get the row number clicked
            var rowClicked = dataGridView.CurrentRow.Index;
            // MessageBox.Show($"You clicked row {rowClicked}");

            var relativePath = dataGridView.Rows[rowClicked].Cells[4].Value.ToString();
            var imageURL = Path.Combine(Application.StartupPath, relativePath);

            // MessageBox.Show($"URL={imageURL}");
            pictureBox1.Load(imageURL);

            var albumsDAO = new AlbumsDAO();

            var album = (Album)dataGridView.Rows[e.RowIndex].DataBoundItem;
            trackBindingSource.DataSource = album.Tracks;

            dataGridView2.DataSource = trackBindingSource;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            // Add a new Item to the database
            var album = new Album
            {
                AlbumName = txt_album.Text,
                ArtistName = txt_artist.Text,
                Year = Int32.Parse(txt_year.Text),
                ImageURL = txt_image.Text,
                Description = txt_description.Text
            };

            var albumsDAO = new AlbumsDAO();
            var result = albumsDAO.AddOneAlbum(album);

            MessageBox.Show($"{result} new row(s) inserted");
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dataGridView = (DataGridView)sender;

            // Get the row number clicked
            var rowClicked = dataGridView.CurrentRow.Index;

            var videoURL = dataGridView.Rows[rowClicked].Cells[3].Value.ToString();

            webView21.Source = new Uri(videoURL);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Get the row number clicked
            var rowClicked = dataGridView2.CurrentRow.Index;
            MessageBox.Show($"You clicked row {rowClicked}");
            var trackID = (int)dataGridView2.Rows[rowClicked].Cells[0].Value;
            MessageBox.Show($"ID of track {trackID}");

            var albumsDao = new AlbumsDAO();

            var result = albumsDao.DeleteTrack(trackID);

            MessageBox.Show($"Result {result}");

            dataGridView2.DataSource = null;
            albums = albumsDao.GetAllAlbums();
        }
    }
}
