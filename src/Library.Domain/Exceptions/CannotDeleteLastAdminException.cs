namespace Library.Domain.Exceptions;

public class CannotDeleteLastAdminException()
    : DomainException("There should be at least one admin in the whole system.") { }
