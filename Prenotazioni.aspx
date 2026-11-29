<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Prenotazioni.aspx.cs" MasterPageFile="Site.Master" Inherits="Verifica.VisualizzaPrenotazioni" %>

<asp:Content runat="server" ID="cntPrenotazioni" ContentPlaceHolderID="MainContent">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-10">

                <div class="card shadow">
                    <div class="card-header bg-primary text-white">
                        <h4 class="mb-0">Le tue prenotazioni</h4>
                    </div>

                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvPrenotazioni" runat="server"
                                CssClass="table table-bordered table-striped table-hover"
                                HeaderStyle-CssClass="table-dark" OnRowCommand="gvPrenotazioni_RowCommand" OnRowDataBound="gvPrenotazioni_RowDataBound" AutoGenerateColumns="false" >
                                <Columns>
                                    <asp:BoundField HeaderText="Id" DataField="Id"/>
                                    <asp:BoundField HeaderText="Data ingresso" DataField="dataIngresso" DataFormatString="{0:dd/MM/yyyy}"/>
                                    <asp:BoundField HeaderText="Data uscita" DataField="dataUscita" DataFormatString="{0:dd/MM/yyyy}"/>
                                    <asp:BoundField HeaderText="Posti letto" DataField="postiLetto"/>
                                    <asp:TemplateField HeaderText="Azioni">
                                        <ItemTemplate>
                                            <asp:LinkButton
                                                ID="lnkDelete"
                                                runat="server"
                                                Text="Elimina"
                                                CssClass="btn btn-sm btn-danger"
                                                CommandName="del"
                                                CommandArgument='<%# Eval("Id") %>'
                                                OnClientClick="return confirm('Sei sicuro di voler eliminare la prenotazione?');" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
