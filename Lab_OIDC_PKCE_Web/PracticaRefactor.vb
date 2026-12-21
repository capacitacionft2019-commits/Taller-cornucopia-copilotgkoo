Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class PracticaRefactor

    Private ReadOnly connectionString As String = "Server=localhost;Database=CornucopiaLabsDB;Trusted_Connection=True;TrustServerCertificate=True;"

    ' Código vulnerable listo para refactorizar
    ' Pseudocódigo:
    ' 1. Convertir el identificador recibido a Integer.
    ' 2. Si la conversión falla, lanzar ArgumentException.
    ' 3. Crear una conexión SQL dentro de Using.
    ' 4. Crear un comando configurado para ejecutar el procedimiento almacenado.
    ' 5. Añadir @Id como parámetro tipado SqlDbType.Int.
    ' 6. Abrir la conexión y ejecutar el borrado.
    '
    ' Procedimiento almacenado requerido:
    ' CREATE OR ALTER PROCEDURE dbo.VE5_BorrarComentario
    '     @Id INT
    ' AS
    ' BEGIN
    '     SET NOCOUNT ON;
    '     DELETE FROM dbo.VE5_Comentarios
    '     WHERE Id = @Id;
    ' END

    Public Sub BorrarComentario(id As String)
        Dim comentarioId As Integer

        If Not Integer.TryParse(id, comentarioId) Then
            Throw New ArgumentException("El identificador del comentario no es válido.", NameOf(id))
        End If

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("dbo.VE5_BorrarComentario", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = comentarioId

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class


