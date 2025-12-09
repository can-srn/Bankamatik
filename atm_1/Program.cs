namespace atm_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string sıfre = "010689";
            double bakiye = 25000;
            int hak = 3;

            KARTLI:
            Console.WriteLine("canbank'a hoşgeldiniz ");
            Console.WriteLine("bu atm'den sadece kartlı işlemler yapılmaktadır");
            Console.WriteLine("kartsız işlemler için müşteri hizzmeterini arayabilirsiniz.");
            Console.WriteLine("müşteri hizmetleri tel no:0552 216 43 75 ");
            Console.WriteLine("kartlı işlemlere devam etmek için lütfen 1'i tuşlayınız ");
            string kartli = Console.ReadLine();

            if (kartli == "1")
            {
                SİFRE:
                   if (hak > 0)
                {
                    Console.WriteLine("Şifrenizi Giriniz:");
                    string sifre = Console.ReadLine();

                    if (sifre == sıfre)

                    {
                     ıslemler:
                        Console.WriteLine("işlemler");
                        Console.WriteLine("1-Para Çekme \b 2-Para Yatırma \b 3-Para Transferi \b 4-Fatura Ödemeleri \b 5-Bilgi Güncelle ");
                        Console.WriteLine("Seçiminiz:");
                        string ıslemlersecım = Console.ReadLine();

                        // 1 - Para Çekme
                        if (ıslemlersecım == "1")
                        {

                            Console.WriteLine("Çekilecek Miktarı giriniz:");
                            int miktar = Convert.ToInt32(Console.ReadLine());

                            if (bakiye >= miktar)

                            {
                                bakiye -= miktar;
                                Console.WriteLine("Paranızı Alınız.");
                                Console.WriteLine("Yeni Bakiye: " + bakiye);

                            }
                            else
                            {
                                Console.WriteLine($"Yetersiz Bakiye! Mevcut: {bakiye} Çekmek istenen: {miktar}");
                            }


                        }
                        // 2 - Para Yatırma
                        else if (ıslemlersecım  == "2")
                        {
                            Console.WriteLine(" 1-Kendi Hesabına \b 2-farklı hesaba ");
                            string yatirmaSecim = Console.ReadLine();
                            if (yatirmaSecim == "1")
                            {
                                Console.WriteLine("Yatırılacak Miktarı giriniz:");
                                int miktar = Convert.ToInt32(Console.ReadLine());
                                bakiye += miktar;
                                Console.WriteLine("Yeni Bakiye: " + bakiye);
                            }
                            else if (yatirmaSecim == "2")
                            {
                                Console.WriteLine("12 Haneli Kart No:");
                                string kartNostr = Console.ReadLine();
                                long kartNo;
                                if (long.TryParse(kartNostr, out kartNo) && kartNostr.Length == 12)
                                {
                                    Console.WriteLine("Yatırılacak Miktarı giriniz:");
                                    int miktar = Convert.ToInt32(Console.ReadLine());
                                    if (bakiye >= miktar)

                                    {
                                        bakiye -= miktar;
                                        Console.WriteLine("Yeni Bakiye: " + bakiye);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Yetersiz Bakiye! Mevcut: {bakiye} Yatırılmak İstenen: {miktar}");
                                    }
                                }
                                else

                                {
                                    Console.WriteLine("Kart numarası 12 rakam olmalıdır!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hatalı tuşlama...");
                            }

                        }
                        // 3 - Para Transfer
                        else if (ıslemlersecım == "3")
                        {

                            Console.WriteLine("EFT - 1\nHavale - 2");
                            string transferSecim = Console.ReadLine();
                            // EFT – IBAN
                            if (transferSecim == "1")
                            {
                                Console.WriteLine("Başında TR olacak şekilde IBAN giriniz:");
                                string IBAN = Console.ReadLine().ToUpper();

                                string IbanTR = IBAN.Substring(0, 2);
                                string IbanNo = IBAN.Substring(2);
                                long Iban;
                                if (IbanTR == "TR" && IbanNo.Length == 12 && long.TryParse(IbanNo, out Iban))
                                {
                                    Console.WriteLine("Transfer Miktarını giriniz:");
                                    int miktar = Convert.ToInt32(Console.ReadLine());
                                    if (bakiye >= miktar)
                                    {
                                        bakiye -= miktar;
                                        Console.WriteLine("Transfer Başarılı.");
                                        Console.WriteLine("Yeni Bakiye: " + bakiye);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Yetersiz Bakiye! Mevcut: {bakiye} Transfer İstenen: {miktar}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("IBAN Hatalı! TR + 12 rakam olmalıdır.");
                                }
                            }
                            // Havale – Hesap No
                            else if (transferSecim == "2")
                            {
                                Console.WriteLine("11 haneli hesap no giriniz:");
                                string hesapNo = Console.ReadLine();
                                long hesapNum;
                                if (hesapNo.Length == 11 && long.TryParse(hesapNo, out hesapNum))
                                {
                                    Console.WriteLine("Transfer Miktarını giriniz:");
                                    int miktar = Convert.ToInt32(Console.ReadLine());
                                    if (bakiye >= miktar)

                                    {

                                        bakiye -= miktar;
                                        Console.WriteLine("Transfer Başarılı.");
                                        Console.WriteLine("Yeni Bakiye: " + bakiye);
                                    }
                                    else
                                    {

                                        Console.WriteLine("Yetersiz Bakiye!");
                                    }
                                }
                                else
                                {

                                    Console.WriteLine("Hesap No Hatalı! 12 rakam olmalıdır.");
                                }

                            }
                            else
                            {
                                Console.WriteLine("Hatalı tuşlama...!");
                            }
                        }
                        // 4 - Fatura Ödemeleri
                        else if (ıslemlersecım == "4")
                        {
                            Console.WriteLine(" 1-Elektrik \b 2-Su \b 3-Doğalgaz \b 4-İnternet ");
                            string faturaSecim = Console.ReadLine();
                            Console.WriteLine("Fatura Tutarı:");
                            double miktar = Convert.ToDouble(Console.ReadLine());
                            if (bakiye >= miktar)
                            {

                                bakiye -= miktar;
                                Console.WriteLine("Faturanız Ödendi.");
                                Console.WriteLine("Yeni Bakiye: " + bakiye);
                            }
                            else
                            {
                                Console.WriteLine("Yetersiz Bakiye...");
                            }
                        }
                        // 5 - Bilgi Güncelleme
                        else if (ıslemlersecım == "5")
                        {
                            Console.WriteLine("Eski Şifreniz:");
                            string oldPass = Console.ReadLine();
                            if (oldPass == sıfre)
                            {
                                Console.WriteLine("Yeni Şifreyi giriniz:");
                                string newPass = Console.ReadLine();
                                Console.WriteLine("Yeni Şifreyi Tekrarlayınız:");
                                string newPass2 = Console.ReadLine();

                                if (newPass == newPass2)
                                {
                                    sıfre = newPass;
                                    Console.WriteLine("Şifreniz Güncellendi.");
                                    Thread.Sleep(2000);
                                    Console.Clear();
                                    goto KARTLI;
                                }
                                else
                                {
                                    Console.WriteLine("Yeni şifreler uyuşmuyor...");
                                }

                            }
                            else
                            {
                                Console.WriteLine("Eski şifre yanlış...");
                            }

                        }
                        else
                        {
                            Console.WriteLine("Hatalı Tuşlama...");
                                
                        }
                        // Menü dönüş
                        Console.WriteLine("islemler - 9  \b Çıkış - 0");
                        string donus = Console.ReadLine();
                        if (donus == "9")
                        {
                            Console.Clear();
                            goto ıslemler;
                        }
                        else
                            Environment.Exit(0);

                    }
                    else
                        hak--;
                    Console.WriteLine("Şifre Hatalı! Kalan Hak: " + hak);
                    goto SİFRE;

                }
            }
            else
            {
                Console.WriteLine("Giriş Hakkınız Bitti.lütfen müşteri hizmetlerini arayınız..");
                Console.WriteLine("müşteri hizemetleri tel no: 0552 216 43 75..");
                Thread.Sleep(50000);
                Console.Clear();
                hak = 3;
                goto KARTLI;
            }
        }
    }
}
