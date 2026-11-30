<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Prenota.aspx.cs" Inherits="Verifica.Prenota" MasterPageFile="~/Site.Master" %>

<asp:Content ID="cntPrenota" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">

                <div class="card shadow">
                    <div class="card-header bg-success text-white">
                        <h4 class="mb-0">Nuova Prenotazione</h4>
                    </div>

                    <div class="card-body">

                        <!-- Data ingresso -->
                        <div class="mb-3">
                            <label class="form-label">Data di ingresso</label>
                            <asp:TextBox
                                ID="txtIngresso"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                            <asp:CustomValidator
                                ErrorMessage="Inserisci una data futura rispetto a quella odierna"
                                ControlToValidate="txtIngresso"
                                runat="server"
                                CssClass="text-danger"
                                OnServerValidate="dateNow_Validate"
                                ClientValidationFunction="dateValidator" />
                        </div>

                        <!-- Data uscita -->
                        <div class="mb-3">
                            <label class="form-label">Data di uscita</label>
                            <asp:TextBox
                                ID="txtUscita"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                            <asp:CompareValidator
                                ErrorMessage="La data di uscita non può essere prima della data di ingresso"
                                ControlToValidate="txtUscita"
                                ControlToCompare="txtIngresso"
                                runat="server"
                                Operator="GreaterThan"
                                CssClass="text-danger"
                                Display="Dynamic"/>
                        </div>

                        <!-- Posti letto -->
                        <div class="mb-3">
                            <label class="form-label">Numero posti letto</label>
                            <asp:TextBox
                                ID="txtPosti"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Number"
                                Min="1" />
                        </div>

                        <!-- Bottone -->
                        <div class="d-grid">
                            <asp:Button
                                Text="Prenota"
                                runat="server"
                                CssClass="btn btn-success"
                                OnClick="btn_Click" />
                        </div>

                    </div>

                    <div class="card-footer text-muted text-center">
                        Compila tutti i campi per confermare la prenotazione
                    </div>
                </div>

            </div>
        </div>
    </div>
    <script>
    function dateValidator(_: object, args: { Value: string, IsValid: boolean }) {
        const parts = args.Value.split('-').map(p => parseInt(p, 10));
        if (parts.length !== 3) { args.IsValid = false; return; }

        const selected = new Date(parts[0], parts[1] - 1, parts[2]);
        const today = new Date();
        today.setHours(0, 0, 0, 0);

        args.IsValid = selected > today;
    }
    </script>
</asp:Content>
