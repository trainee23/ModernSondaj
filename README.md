cd /d D:\ModernSondaj
(
echo bin/
echo obj/
echo .vs/
echo *.user
echo *.suo
) > .gitignore
(
echo # ModernSondaj
echo.
echo .NET 10 ile gelistirilmis konsol tabanli sondaj ve alan hesaplama uygulamasi.
) > README.md
dir /a