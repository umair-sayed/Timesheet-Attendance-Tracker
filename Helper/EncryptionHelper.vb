Imports System.Security.Cryptography
Imports System.IO

Public Class EncryptionHelper
    Public Shared Function DecryptStringAES(ByVal cipherText As String) As String
        Dim keybytes = Encoding.UTF8.GetBytes("8080808080808080")
        Dim iv = Encoding.UTF8.GetBytes("8080808080808080")

        Dim encrypted = Convert.FromBase64String(cipherText)
        Dim decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv)
        Return String.Format(decriptedFromJavascript)
    End Function


    Private Shared Function EncryptStringToBytes(ByVal plainText As String, ByVal key As Byte(), ByVal iv As Byte()) As Byte()
        If plainText Is Nothing OrElse plainText.Length <= 0 Then
            Throw New ArgumentNullException("plainText")
        End If
        If key Is Nothing OrElse key.Length <= 0 Then
            Throw New ArgumentNullException("key")
        End If
        If iv Is Nothing OrElse iv.Length <= 0 Then
            Throw New ArgumentNullException("key")
        End If
        Dim encrypted As Byte()
        Using rijAlg = New RijndaelManaged()
            rijAlg.Mode = CipherMode.CBC
            rijAlg.Padding = PaddingMode.PKCS7
            rijAlg.FeedbackSize = 128

            rijAlg.Key = key
            rijAlg.IV = iv

            Dim encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV)

            Using msEncrypt = New MemoryStream()
                Using csEncrypt = New CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)
                    Using swEncrypt = New StreamWriter(csEncrypt)
                        swEncrypt.Write(plainText)
                    End Using
                    encrypted = msEncrypt.ToArray()
                End Using
            End Using
        End Using
        Return encrypted
    End Function


    Private Shared Function DecryptStringFromBytes(ByVal cipherText As Byte(), ByVal key As Byte(), ByVal iv As Byte()) As String

        If cipherText Is Nothing OrElse cipherText.Length <= 0 Then
            Throw New ArgumentNullException("cipherText")
        End If
        If key Is Nothing OrElse key.Length <= 0 Then
            Throw New ArgumentNullException("key")
        End If
        If iv Is Nothing OrElse iv.Length <= 0 Then
            Throw New ArgumentNullException("key")
        End If

        Dim plaintext As String = Nothing

        Using rijAlg = New RijndaelManaged()
            rijAlg.Mode = CipherMode.CBC
            rijAlg.Padding = PaddingMode.PKCS7
            rijAlg.FeedbackSize = 128

            rijAlg.Key = key
            rijAlg.IV = iv

            Dim decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV)

            Try
                Using msDecrypt = New MemoryStream(cipherText)
                    Using csDecrypt = New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)

                        Using srDecrypt = New StreamReader(csDecrypt)
                            plaintext = srDecrypt.ReadToEnd()
                        End Using
                    End Using
                End Using
            Catch
                plaintext = "keyError"
            End Try
        End Using

        Return plaintext
    End Function
End Class
