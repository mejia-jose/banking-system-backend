
/** Se hace uso de record para definir los datos de entrada de forma inmutable **/
public record RegisterUserCommand(
    string FullName, 
    string Email, 
    string Password
);