Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports Lab_OIDC_PKCE_Web

Namespace Lab_OIDC_PKCE_Web.Tests
    <TestClass>
    Public Class OIDC_VulnerableTests
        <TestMethod>
        <TestCategory("Integracion")>
        Public Sub BuscarAutorInseguro_IdValido_ReturnaAutorSinError()
            ' Arrange
            Dim idComentario As String = "1"

            ' Act
            Dim autor As String = OIDC_Vulnerable.BuscarAutorInseguro(idComentario)

            ' Assert
            Console.WriteLine(
                If(
                    autor Is Nothing,
                    "Estado: ID válido procesado, pero no se encontró el autor.",
                    $"Estado: autor encontrado: {autor}"
                )
            )

            Assert.IsTrue(
                autor Is Nothing OrElse Not String.IsNullOrWhiteSpace(autor),
                "La ejecución debe finalizar sin error."
            )
        End Sub

        <TestMethod>
        Public Sub BuscarAutorInseguro_InyeccionSql_ReturnaNothing()
            ' Arrange
            Dim idComentario As String = "1 OR 1=1"

            ' Act
            Dim autor As String = OIDC_Vulnerable.BuscarAutorInseguro(idComentario)

            ' Assert
            If autor Is Nothing Then
                Console.WriteLine(
                    "Resultado esperado: la entrada fue bloqueada y no llegó a la base de datos."
                )
            Else
                Console.WriteLine(
                    $"Respuesta inesperada: se recibió el autor '{autor}'."
                )
            End If

            Assert.IsNull(
                autor,
                "La entrada '1 OR 1=1' debe ser rechazada por TryParse y devolver Nothing."
            )
        End Sub
    End Class
End Namespace

