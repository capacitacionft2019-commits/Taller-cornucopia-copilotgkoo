Imports System.Collections.Concurrent
Imports System.Data
Imports Microsoft.Data.SqlClient

Public Module OIDC_Vulnerable
    Private ReadOnly connectionString As String = "Server=(localdb)\MSSQLLocalDB;Database=CornucopiaLabsDB;Integrated Security=True;TrustServerCertificate=True;"
    Public CodigosEmitidos As New ConcurrentDictionary(Of String, String)()

    ' Verifica que el usuario exista en la base de datos local CornucopiaLabsDB.
    ' Si dbo.VE5_ExisteUsuarioEnBD no existe, crear primero:
    ' CREATE PROCEDURE dbo.VE5_ExisteUsuarioEnBD
    '     @Autor NVARCHAR(256)
    ' AS
    ' BEGIN
    '     SET NOCOUNT ON;
    '
    '     SELECT COUNT(1)
    '     FROM dbo.VE5_Comentarios
    '     WHERE Autor = @Autor;
    ' END
    Public Function ExisteUsuarioEnBD(autor As String) As Boolean
        Using conn As New Microsoft.Data.SqlClient.SqlConnection(connectionString)
            Using cmd As New Microsoft.Data.SqlClient.SqlCommand(
                "dbo.VE5_ExistsUsuarioEnBD",
                conn)

                cmd.CommandType = CommandType.StoredProcedure

                Dim parametroautor As Microsoft.Data.SqlClient.SqlParameter =
                    cmd.Parameters.Add("@Autor", SqlDbType.NVarChar, 256)
                parametroautor.Value = If(autor, String.Empty)

                conn.Open()

                Dim resultado = cmd.ExecuteScalar()
                Return resultado IsNot Nothing AndAlso
                       Not Convert.IsDBNull(resultado) AndAlso
                       Convert.ToInt32(resultado) > 0
            End Using
        End Using
    End Function

    ' 1. VULNERABLE: Emite un código de autorización sin PKCE
    Public Function EmitirCodigoVulnerable(usuario As String) As String
        If Not ExisteUsuarioEnBD(usuario) Then Return Nothing

        Dim code As String = "AUTH_CODE_" & Guid.NewGuid().ToString("N").Substring(0, 8)
        CodigosEmitidos(code) = usuario
        Return code
    End Function

    ' 2. VULNERABLE: Canjea el code sin exigir code_verifier (permite robo de sesión)
    Public Function CanjearTokenVulnerable(code As String) As String
        Dim usuario As String = ""
        If CodigosEmitidos.TryRemove(code, usuario) Then
            Return $"ID_TOKEN_JWT_VALIDO_PARA_{usuario.ToUpper()}"
        End If
        Return Nothing
    End Function
    ' Función que cuenta cuántos registros existen en la tabla dbo.VE5_Comentarios usando Microsoft.Data.SqlClient y bloque Using
    Public Function ContarRegistros() As Integer
        Dim query As String = "SELECT COUNT(*) FROM dbo.VE5_Comentarios"
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    Public Function BuscarAutorInseguro(idComentario As String) As String
        Dim id As Integer

        If Not Integer.TryParse(idComentario, id) Then
            Return Nothing
        End If

        ' Procedimiento requerido:
        ' CREATE PROCEDURE dbo.VE5_BuscarAutorPorId
        '     @Id INT
        ' AS
        ' BEGIN
        '     SET NOCOUNT ON;
        '     SELECT Autor
        '     FROM dbo.VE5_Comentarios
        '     WHERE Id = @Id;
        ' END;

        Using conn As New SqlConnection(connectionString)
            conn.Open()

            Using cmd As New SqlCommand("dbo.VE5_BuscarAutorPorId", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id

                Dim resultado As Object = cmd.ExecuteScalar()

                If resultado Is Nothing OrElse resultado Is DBNull.Value Then
                    Return Nothing
                End If

                Return Convert.ToString(resultado)
            End Using
        End Using
    End Function


    Public Class ComentarioDto
        Public Property Id As Integer
        Public Property Autor As String
        Public Property Contenido As String
        Public Property FechaCreacion As DateTime

    End Class

    Public Function GenerarReporteOptimizado(comentarios As List(Of String)) As String
        Dim reporte As New System.Text.StringBuilder()

        For Each item As String In comentarios
            reporte.Append("Comentario: ").Append(item).AppendLine()
        Next

        Return reporte.ToString()
    End Function

    Public Function GenerarReporteSinOptimizar(comentarios As List(Of String)) As String
        Dim reporte As String = ""
        For Each item In comentarios
            reporte = reporte & "Comentario: " & item & vbCrLf
        Next
        Return reporte
    End Function


End Module

