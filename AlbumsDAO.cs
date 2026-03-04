using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseSQLMusicApp
{
    internal class AlbumsDAO
    {
        String connectionString = "datasource=localhost;port=3306;username=root;password=root;database=music2";
        
        // Version 1 only contains fake data. No connection to actual db yet.
        public List<Album> albums = new List<Album>();

        public List<Album> GetAllAlbums()
        {
            // Start with an empty list
            var returnThese = new List<Album>();

            // Connect to the MySQL server
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            // Define the sql statement to fetch all albums
            var command = new MySqlCommand("SELECT ID, ALBUM_TITLE, ARTIST, YEAR, IMAGE_NAME, DESCRIPTION FROM ALBUMS", connection);

            using (var reader = command.ExecuteReader())
            {
                while(reader.Read())
                {
                    var a = new Album
                    {
                        ID = reader.GetInt32(0),
                        AlbumName = reader.GetString(1),
                        ArtistName = reader.GetString(2),
                        Year = reader.GetInt32(3),

                        ImageURL = reader.GetString(4),
                        Description = reader.GetString(5)
                    };

                    a.Tracks = GetTracksForAlbum(a.ID);

                    returnThese.Add(a);
                }
            }

            connection.Close();

            return returnThese;
        }

        public List<Album> SearchTitles(String searchTerm)
        {
            // Start with an empty list
            var returnThese = new List<Album>();

            // Connect to the MySQL server
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            var searchWildPhrase = "%" + searchTerm + "%";

            // Define the sql statement to fetch all albums
            var command = new MySqlCommand();
            command.CommandText = "SELECT ID, ALBUM_TITLE, ARTIST, YEAR, IMAGE_NAME, DESCRIPTION FROM ALBUMS WHERE ALBUM_TITLE LIKE @search";
            command.Parameters.AddWithValue("@search", searchWildPhrase);
            command.Connection = connection;

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var a = new Album
                    {
                        ID = reader.GetInt32(0),
                        AlbumName = reader.GetString(1),
                        ArtistName = reader.GetString(2),
                        Year = reader.GetInt32(3),

                        ImageURL = reader.GetString(4),
                        Description = reader.GetString(5)
                    };
                    returnThese.Add(a);
                }
            }

            connection.Close();

            return returnThese;
        }

        internal int AddOneAlbum(Album album)
        {
            // Connect to the MySQL server
            var connection = new MySqlConnection(connectionString);
            connection.Open();

            // Define the SQL statement to fetch all albums
            var command = new MySqlCommand("INSERT INTO albums (ALBUM_TITLE, ARTIST, YEAR, IMAGE_NAME, DESCRIPTION) VALUES (@albumtitle, @artist, @year, @imageURL, @description)", connection);

            command.Parameters.AddWithValue("@albumtitle", album.AlbumName);
            command.Parameters.AddWithValue("@artist", album.ArtistName);
            command.Parameters.AddWithValue("@year", album.Year);
            command.Parameters.AddWithValue("@imageURL", album.ImageURL);
            command.Parameters.AddWithValue("@description", album.Description);

            var newRows = command.ExecuteNonQuery();

            connection.Close();

            return newRows;
        }

        public List<Track> GetTracksForAlbum(int albumID)
        {
            // Start with an empty list
            List<Track> returnThese = new List<Track>();

            // Connect to the MySQL server
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            // Define the sql statement to fetch all tracks
            var command = new MySqlCommand();
            command.CommandText = "SELECT * FROM TRACKS WHERE albums_ID = @albumid";
            command.Parameters.AddWithValue("@albumid", albumID);
            command.Connection = connection;

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var t = new Track
                    {
                      ID = reader.GetInt32(0),
                      Name = reader.GetString(1),
                      Number = reader.GetInt32(2),
                      VideoURL = reader.GetString(3),
                      Lyrics = reader.GetString(4)
                    };
                    returnThese.Add(t);
                }
            }

            connection.Close();

            return returnThese;
        }

        public List<JObject> GetTracksUsingJoin(int albumID)
        {
            // Start with an empty list
            var returnThese = new List<JObject>();

            // Connect to the MySQL server
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            // Define the sql statement to fetch all tracks
            var command = new MySqlCommand();
            command.CommandText = "SELECT t.ID AS trackID, a.ALBUM_TITLE, `track_title`, `video_url`, `lyrics` FROM `tracks` AS t JOIN `albums` AS a ON t.albums_ID = a.ID WHERE albums_ID = @albumid";
            command.Parameters.AddWithValue("@albumid", albumID);
            command.Connection = connection;

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var newTrack = new JObject();

                    for (int i = 0; i < reader.FieldCount; i++)
                        newTrack.Add(reader.GetName(i).ToString(), reader.GetValue(i).ToString());

                    returnThese.Add(newTrack);
                }
            }

            connection.Close();

            return returnThese;
        }

        internal object DeleteTrack(int trackID)
        {
            // Connect to MySQL server
            var connection = new MySqlConnection(connectionString);
            connection.Open();

            // Define the SQL statement to fetch all albums
            var command = new MySqlCommand("DELETE FROM `tracks` WHERE `tracks`.`ID` = @trackID;", connection);

            command.Parameters.AddWithValue("@trackID", trackID);

            var result = command.ExecuteNonQuery();
            connection.Close();

            return result;
        }
    }
}
