using System;
using System.Net;
using System.Diagnostics;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Policy;

namespace ServiceID
{
    public partial class Form1 : Form
    {
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            label_id2.Click += button_check_Click;
            PlaceholderID();
            PlaceholderEmail();
        }

        private void textBox_name_Enter(object sender, EventArgs e)
        {
            if (textBox_name.Text == "Введите ID...") textBox_name.Text = "";
        }

        private void textBox_name_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_name.Text)) PlaceholderID();
        }

        private void PlaceholderID()
        {
            textBox_name.Text = "Введите ID...";
        }

        private void textBox_email_Enter(object sender, EventArgs e)
        {
            if (textBox_email.Text == "Введите Email...") textBox_email.Text = "";
        }

        private void textBox_email_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_email.Text)) PlaceholderEmail();
        }

        private void PlaceholderEmail()
        {
            textBox_email.Text = "Введите Email...";
        }

        private void checkBox_all_CheckedChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.CheckBox sourceCheckBox = sender as System.Windows.Forms.CheckBox;

            foreach (Control control in Controls)
            {
                if (control is System.Windows.Forms.CheckBox checkBox && checkBox != sourceCheckBox && checkBox.BackColor != Color.FromArgb(232, 17, 35) && checkBox.BackColor != Color.LawnGreen)
                {
                    checkBox.Checked = sourceCheckBox.Checked;
                }
            }
        }

        private void label_delete_Click(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control is System.Windows.Forms.CheckBox checkBox)
                {
                    checkBox.BackColor = Color.White;
                    checkBox.Checked = false;
                    checkBox.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
                    checkBox.FlatAppearance.MouseDownBackColor = SystemColors.Highlight;
                    checkBox.FlatAppearance.MouseOverBackColor = SystemColors.Highlight;
                }
            }

        }

        private void button_generate_Click(object sender, EventArgs e)
        {
            if (IDValid(textBox_name.Text))
            {
                List<string> lines = File.ReadAllLines("generation.csv").ToList();
                textBox_name.Text = lines[random.Next(lines.Count)].Replace("{ID}", textBox_name.Text);
            }
            else MessageBox.Show("Некорректный ID для генерации!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Check(System.Windows.Forms.CheckBox checkBox, string url)
        {
            if (checkBox.Checked || checkBox.BackColor == Color.FromArgb(232, 17, 35) || checkBox.BackColor == Color.LawnGreen)
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                try
                {
                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    {
                        checkBox.BackColor = Color.FromArgb(232, 17, 35);
                        checkBox.Checked = false;
                        checkBox.FlatAppearance.CheckedBackColor = Color.FromArgb(232, 17, 35);
                        checkBox.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 17, 35);
                        checkBox.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
                    }
                }
                catch (WebException ex)
                {
                    checkBox.BackColor = Color.LawnGreen;
                    checkBox.Checked = false;
                    checkBox.FlatAppearance.CheckedBackColor = Color.LawnGreen;
                    checkBox.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
                    checkBox.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
                }
            }
        }

        private bool EmailValid(string email)
        {
            return Regex.IsMatch(email, @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$");
        }

        private bool IDValid(string id)
        {
            return Regex.IsMatch(id, @"^[A-Za-z0-9_]+(?:[.][A-Za-z0-9_]+)*$");
        }

        private bool RedPlatform()
        {
            return Controls.OfType<System.Windows.Forms.CheckBox>().Any(checkBox => checkBox.BackColor == Color.FromArgb(232, 17, 35));
        }

        private bool CheckPlatform()
        {
            return Controls.OfType<System.Windows.Forms.CheckBox>().Any(checkBox => checkBox.Checked);
        }

        private void button_check_Click(object sender, EventArgs e)
        {
            if (IDValid(textBox_name.Text))
            {
                if (CheckPlatform())
                {
                    button_check.Image = Properties.Resources.loading;
                    Check(checkBox_vk, $"https://vk.com/{textBox_name.Text}");
                    Check(checkBox_telegram, $"https://t.me/{textBox_name.Text}");
                    Check(checkBox_snapchat, $"https://www.snapchat.com/add/{textBox_name.Text}");
                    Check(checkBox_youtube, $"https://www.youtube.com/@{textBox_name.Text}");
                    Check(checkBox_tiktok, $"https://www.tiktok.com/@{textBox_name.Text}");
                    Check(checkBox_vimeo, $"https://vimeo.com/{textBox_name.Text}");
                    Check(checkBox_rumble, $"https://rumble.com/user/{textBox_name.Text}");
                    Check(checkBox_dzen, $"https://dzen.ru/{textBox_name.Text}");
                    Check(checkBox_myspace, $"https://myspace.com/{textBox_name.Text}");
                    Check(checkBox_reddit, $"https://www.reddit.com/user/{textBox_name.Text}/");
                    Check(checkBox_pikabu, $"https://pikabu.ru/@{textBox_name.Text}");
                    Check(checkBox_blogger, $"https://{textBox_name.Text}.blogspot.com");
                    Check(checkBox_livejournal, $"https://{textBox_name.Text}.livejournal.com");
                    Check(checkBox_fandom, $"https://www.fandom.com/u/{textBox_name.Text}");
                    Check(checkBox_wordpress, $"https://{textBox_name.Text}.wordpress.com");
                    Check(checkBox_spotify, $"https://open.spotify.com/user/{textBox_name.Text}");
                    Check(checkBox_yandexmusic, $"https://music.yandex.ru/users/{textBox_name.Text}/playlists");
                    Check(checkBox_bandcamp, $"https://bandcamp.com/{textBox_name.Text}");
                    Check(checkBox_lastfm, $"https://www.last.fm/user/{textBox_name.Text}");
                    Check(checkBox_coub, $"https://coub.com/{textBox_name.Text}");
                    Check(checkBox_twitch, $"https://www.twitch.tv/{textBox_name.Text}");
                    Check(checkBox_vkplay, $"https://vkplay.live/{textBox_name.Text}");
                    Check(checkBox_kick, $"https://kick.com/{textBox_name.Text}");
                    Check(checkBox_goodgame, $"https://goodgame.ru/{textBox_name.Text}");
                    Check(checkBox_wasd, $"https://nuum.ru/channel/{textBox_name.Text}");
                    Check(checkBox_kinopoisk, $"https://mykp.ru/{textBox_name.Text}");
                    Check(checkBox_steam, $"https://steamcommunity.com/id/{textBox_name.Text}");
                    Check(checkBox_minecraft, $"https://minecraftuuid.com/?search={textBox_name.Text}");
                    Check(checkBox_osu, $"https://osu.ppy.sh/users/{textBox_name.Text}");
                    Check(checkBox_askfm, $"https://ask.fm/{textBox_name.Text}");
                    Check(checkBox_wikipedia, $"https://en.wikipedia.org/wiki/Special:CentralAuth/{textBox_name.Text}");
                    Check(checkBox_github, $"https://github.com/{textBox_name.Text}");
                    Check(checkBox_habr, $"https://habr.com/ru/users/{textBox_name.Text}");
                    Check(checkBox_gitlab, $"https://gitlab.com/{textBox_name.Text}");
                    Check(checkBox_trello, $"https://trello.com/u/{textBox_name.Text}/activity");
                    Check(checkBox_ifttt, $"https://ifttt.com/p/{textBox_name.Text}");
                    Check(checkBox_pastebin, $"https://pastebin.com/u/{textBox_name.Text}");
                    Check(checkBox_boosty, $"https://boosty.to/{textBox_name.Text}");
                    Check(checkBox_onlyfans, $"https://onlyfans.com/{textBox_name.Text}");
                    Check(checkBox_donationalerts, $"https://www.donationalerts.com/r/{textBox_name.Text}");
                    Check(checkBox_icq, $"https://icq.im/{textBox_name.Text}");
                    Check(checkBox_9gag, $"https://9gag.com/u/{textBox_name.Text}");
                    Check(checkBox_deviantart, $"https://www.deviantart.com/{textBox_name.Text}");
                    Check(checkBox_artstation, $"https://www.artstation.com/{textBox_name.Text}");
                    Check(checkBox_pinterest, $"https://www.pinterest.com/{textBox_name.Text}/");
                    Check(checkBox_imgur, $"https://imgur.com/user/{textBox_name.Text}");
                    Check(checkBox_tumblr, $"https://www.tumblr.com/{textBox_name.Text}");
                    Check(checkBox_etsy, $"https://www.etsy.com/shop/{textBox_name.Text}");
                    // VPN
                    Check(checkBox_facebook, $"https://www.facebook.com/{textBox_name.Text}");
                    Check(checkBox_twitter, $"https://twitter.com/{textBox_name.Text}");
                    Check(checkBox_instagram, $"https://www.instagram.com/{textBox_name.Text}/");
                    Check(checkBox_soundcloud, $"https://soundcloud.com/{textBox_name.Text}");
                    Check(checkBox_quora, $"https://www.quora.com/profile/{textBox_name.Text}");
                    Check(checkBox_patreon, $"https://www.patreon.com/{textBox_name.Text}");
                    button_check.Image = Properties.Resources.search;
                }
                else MessageBox.Show("Не выбраны социальные сети для проверки ID!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else MessageBox.Show("Некорректный ID для проверки!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Email(System.Windows.Forms.CheckBox checkBox, string link)
        {
            if (checkBox.BackColor == Color.FromArgb(232, 17, 35))
            {
                MySqlConnection connection = new MySqlConnection("server=localhost;database=serviceid;uid=root;pwd=\"\";");
                connection.Open();
                MySqlCommand command = new MySqlCommand("INSERT INTO emails (email, link) VALUES (@Email, @Link)", connection);
                command.Parameters.AddWithValue("@Email", textBox_email.Text);
                command.Parameters.AddWithValue("@Link", link);
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        private void button_email_Click(object sender, EventArgs e)
        {
            if (EmailValid(textBox_email.Text))
            {
                if (IDValid(textBox_name.Text))
                {
                    if (RedPlatform())
                    {
                        Email(checkBox_vk, $"https://vk.com/{textBox_name.Text}");
                        Email(checkBox_telegram, $"https://t.me/{textBox_name.Text}");
                        Email(checkBox_snapchat, $"https://www.snapchat.com/add/{textBox_name.Text}");
                        Email(checkBox_youtube, $"https://www.youtube.com/@{textBox_name.Text}");
                        Email(checkBox_tiktok, $"https://www.tiktok.com/@{textBox_name.Text}");
                        Email(checkBox_vimeo, $"https://vimeo.com/{textBox_name.Text}");
                        Email(checkBox_rumble, $"https://rumble.com/user/{textBox_name.Text}");
                        Email(checkBox_dzen, $"https://dzen.ru/{textBox_name.Text}");
                        Email(checkBox_myspace, $"https://myspace.com/{textBox_name.Text}");
                        Email(checkBox_reddit, $"https://www.reddit.com/user/{textBox_name.Text}/");
                        Email(checkBox_pikabu, $"https://pikabu.ru/@{textBox_name.Text}");
                        Email(checkBox_blogger, $"https://{textBox_name.Text}.blogspot.com");
                        Email(checkBox_livejournal, $"https://{textBox_name.Text}.livejournal.com");
                        Email(checkBox_fandom, $"https://www.fandom.com/u/{textBox_name.Text}");
                        Email(checkBox_wordpress, $"https://{textBox_name.Text}.wordpress.com");
                        Email(checkBox_spotify, $"https://open.spotify.com/user/{textBox_name.Text}");
                        Email(checkBox_yandexmusic, $"https://music.yandex.ru/users/{textBox_name.Text}/playlists");
                        Email(checkBox_bandcamp, $"https://bandcamp.com/{textBox_name.Text}");
                        Email(checkBox_lastfm, $"https://www.last.fm/user/{textBox_name.Text}");
                        Email(checkBox_coub, $"https://coub.com/{textBox_name.Text}");
                        Email(checkBox_twitch, $"https://www.twitch.tv/{textBox_name.Text}");
                        Email(checkBox_vkplay, $"https://vkplay.live/{textBox_name.Text}");
                        Email(checkBox_kick, $"https://kick.com/{textBox_name.Text}");
                        Email(checkBox_goodgame, $"https://goodgame.ru/{textBox_name.Text}");
                        Email(checkBox_wasd, $"https://nuum.ru/channel/{textBox_name.Text}");
                        Email(checkBox_kinopoisk, $"https://mykp.ru/{textBox_name.Text}");
                        Email(checkBox_steam, $"https://steamcommunity.com/id/{textBox_name.Text}");
                        Email(checkBox_minecraft, $"https://minecraftuuid.com/?search={textBox_name.Text}");
                        Email(checkBox_osu, $"https://osu.ppy.sh/users/{textBox_name.Text}");
                        Email(checkBox_askfm, $"https://ask.fm/{textBox_name.Text}");
                        Email(checkBox_wikipedia, $"https://en.wikipedia.org/wiki/Special:CentralAuth/{textBox_name.Text}");
                        Email(checkBox_github, $"https://github.com/{textBox_name.Text}");
                        Email(checkBox_habr, $"https://habr.com/ru/users/{textBox_name.Text}");
                        Email(checkBox_gitlab, $"https://gitlab.com/{textBox_name.Text}");
                        Email(checkBox_trello, $"https://trello.com/u/{textBox_name.Text}/activity");
                        Email(checkBox_ifttt, $"https://ifttt.com/p/{textBox_name.Text}");
                        Email(checkBox_pastebin, $"https://pastebin.com/u/{textBox_name.Text}");
                        Email(checkBox_boosty, $"https://boosty.to/{textBox_name.Text}");
                        Email(checkBox_onlyfans, $"https://onlyfans.com/{textBox_name.Text}");
                        Email(checkBox_donationalerts, $"https://www.donationalerts.com/r/{textBox_name.Text}");
                        Email(checkBox_icq, $"https://icq.im/{textBox_name.Text}");
                        Email(checkBox_9gag, $"https://9gag.com/u/{textBox_name.Text}");
                        Email(checkBox_deviantart, $"https://www.deviantart.com/{textBox_name.Text}");
                        Email(checkBox_artstation, $"https://www.artstation.com/{textBox_name.Text}");
                        Email(checkBox_pinterest, $"https://www.pinterest.com/{textBox_name.Text}/");
                        Email(checkBox_imgur, $"https://imgur.com/user/{textBox_name.Text}");
                        Email(checkBox_tumblr, $"https://www.tumblr.com/{textBox_name.Text}");
                        Email(checkBox_etsy, $"https://www.etsy.com/shop/{textBox_name.Text}");
                        Email(checkBox_facebook, $"https://www.facebook.com/{textBox_name.Text}");
                        Email(checkBox_twitter, $"https://twitter.com/{textBox_name.Text}");
                        Email(checkBox_instagram, $"https://www.instagram.com/{textBox_name.Text}/");
                        Email(checkBox_soundcloud, $"https://soundcloud.com/{textBox_name.Text}");
                        Email(checkBox_quora, $"https://www.quora.com/profile/{textBox_name.Text}");
                        Email(checkBox_patreon, $"https://www.patreon.com/{textBox_name.Text}");
                        MessageBox.Show("Данные успешно добавлены в базу данных!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else MessageBox.Show("Ваш ID не занят на выбранных платформах!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else MessageBox.Show("Некорректный ID для уведомления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else MessageBox.Show("Некорректный Email!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Link(System.Windows.Forms.CheckBox checkBox, string url)
        {
            if (checkBox.Checked) checkBox.ForeColor = Color.White;
            else checkBox.ForeColor = Color.Black;
            if ((checkBox.BackColor == Color.FromArgb(232, 17, 35) || checkBox.BackColor == Color.LawnGreen) && checkBox.Checked)
            {
                Process.Start(url);
                checkBox.Checked = false;
            }
        }

        private void checkBox_vk_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_vk, $"https://vk.com/{textBox_name.Text}");
        }

        private void checkBox_facebook_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_facebook, $"https://www.facebook.com/{textBox_name.Text}");
        }

        private void checkBox_twitter_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_twitter, $"https://twitter.com/{textBox_name.Text}");
        }

        private void checkBox_telegram_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_telegram, $"https://t.me/{textBox_name.Text}");
        }

        private void checkBox_instagram_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_instagram, $"https://www.instagram.com/{textBox_name.Text}/");
        }

        private void checkBox_snapchat_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_snapchat, $"https://www.snapchat.com/add/{textBox_name.Text}");
        }

        private void checkBox_youtube_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_youtube, $"https://www.youtube.com/@{textBox_name.Text}");
        }

        private void checkBox_tiktok_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_tiktok, $"https://www.tiktok.com/@{textBox_name.Text}");
        }

        private void checkBox_vimeo_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_vimeo, $"https://vimeo.com/{textBox_name.Text}");
        }

        private void checkBox_rumble_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_rumble, $"https://rumble.com/user/{textBox_name.Text}");
        }

        private void checkBox_dzen_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_dzen, $"https://dzen.ru/{textBox_name.Text}");
        }

        private void checkBox_myspace_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_myspace, $"https://myspace.com/{textBox_name.Text}");
        }

        private void checkBox_reddit_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_reddit, $"https://www.reddit.com/user/{textBox_name.Text}/");
        }

        private void checkBox_pikabu_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_pikabu, $"https://pikabu.ru/@{textBox_name.Text}");
        }

        private void checkBox_blogger_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_blogger, $"https://{textBox_name.Text}.blogspot.com");
        }

        private void checkBox_livejournal_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_livejournal, $"https://{textBox_name.Text}.livejournal.com");
        }

        private void checkBox_fandom_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_fandom, $"https://www.fandom.com/u/{textBox_name.Text}");
        }

        private void checkBox_wordpress_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_wordpress, $"https://{textBox_name.Text}.wordpress.com");
        }

        private void checkBox_spotify_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_spotify, $"https://open.spotify.com/user/{textBox_name.Text}");
        }

        private void checkBox_soundcloud_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_soundcloud, $"https://soundcloud.com/{textBox_name.Text}");
        }

        private void checkBox_yandexmusic_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_yandexmusic, $"https://music.yandex.ru/users/{textBox_name.Text}/playlists");
        }

        private void checkBox_bandcamp_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_bandcamp, $"https://bandcamp.com/{textBox_name.Text}");
        }

        private void checkBox_lastfm_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_lastfm, $"https://www.last.fm/user/{textBox_name.Text}");
        }

        private void checkBox_coub_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_coub, $"https://coub.com/{textBox_name.Text}");
        }

        private void checkBox_twitch_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_twitch, $"https://www.twitch.tv/{textBox_name.Text}");
        }

        private void checkBox_vkplay_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_vkplay, $"https://vkplay.live/{textBox_name.Text}");
        }

        private void checkBox_kick_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_kick, $"https://kick.com/{textBox_name.Text}");
        }

        private void checkBox_goodgame_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_goodgame, $"https://goodgame.ru/{textBox_name.Text}");
        }

        private void checkBox_wasd_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_wasd, $"https://nuum.ru/channel/{textBox_name.Text}");
        }

        private void checkBox_kinopoisk_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_kinopoisk, $"https://mykp.ru/{textBox_name.Text}");
        }

        private void checkBox_steam_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_steam, $"https://steamcommunity.com/id/{textBox_name.Text}");
        }

        private void checkBox_minecraft_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_minecraft, $"https://minecraftuuid.com/?search={textBox_name.Text}");
        }

        private void checkBox_osu_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_osu, $"https://osu.ppy.sh/users/{textBox_name.Text}");
        }

        private void checkBox_askfm_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_askfm, $"https://ask.fm/{textBox_name.Text}");
        }

        private void checkBox_quora_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_quora, $"https://www.quora.com/profile/{textBox_name.Text}");
        }

        private void checkBox_wikipedia_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_wikipedia, $"https://en.wikipedia.org/wiki/Special:CentralAuth/{textBox_name.Text}");
        }

        private void checkBox_github_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_github, $"https://github.com/{textBox_name.Text}");
        }

        private void checkBox_habr_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_habr, $"https://habr.com/ru/users/{textBox_name.Text}");
        }

        private void checkBox_gitlab_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_gitlab, $"https://gitlab.com/{textBox_name.Text}");
        }

        private void checkBox_trello_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_trello, $"https://trello.com/u/{textBox_name.Text}/activity");
        }

        private void checkBox_ifttt_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_ifttt, $"https://ifttt.com/p/{textBox_name.Text}");
        }

        private void checkBox_pastebin_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_pastebin, $"https://pastebin.com/u/{textBox_name.Text}");
        }

        private void checkBox_boosty_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_boosty, $"https://boosty.to/{textBox_name.Text}");
        }

        private void checkBox_patreon_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_patreon, $"https://www.patreon.com/{textBox_name.Text}");
        }

        private void checkBox_onlyfans_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_onlyfans, $"https://onlyfans.com/{textBox_name.Text}");
        }

        private void checkBox_donationalerts_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_donationalerts, $"https://www.donationalerts.com/r/{textBox_name.Text}");
        }

        private void checkBox_icq_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_icq, $"https://icq.im/{textBox_name.Text}");
        }

        private void checkBox_9gag_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_9gag, $"https://9gag.com/u/{textBox_name.Text}");
        }

        private void checkBox_deviantart_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_deviantart, $"https://www.deviantart.com/{textBox_name.Text}");
        }

        private void checkBox_artstation_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_artstation, $"https://www.artstation.com/{textBox_name.Text}");
        }

        private void checkBox_pinterest_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_pinterest, $"https://www.pinterest.com/{textBox_name.Text}/");
        }

        private void checkBox_imgur_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_imgur, $"https://imgur.com/user/{textBox_name.Text}");
        }

        private void checkBox_tumblr_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_tumblr, $"https://www.tumblr.com/{textBox_name.Text}");
        }

        private void checkBox_etsy_CheckedChanged(object sender, EventArgs e)
        {
            Link(checkBox_etsy, $"https://www.etsy.com/shop/{textBox_name.Text}");
        }

        private void label_zardania_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/zardania");
        }

        private void label_about_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void label_instruction_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void label_faq_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }
    }
}