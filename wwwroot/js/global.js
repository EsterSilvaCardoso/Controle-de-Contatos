document.addEventListener("DOMContentLoaded", function () {

    const tabelaContatos = document.getElementById('table-contatos');

    $(document).ready(function () {
        getDatatable('#table-contatos');
        getDatatable('#table-usuarios');
        })

    function getDatatable(id){
        $(id).DataTable({
            "ordering": true,
            "paging": true,
            "searching": true,
            "oLanguage": {
                "sEmptyTable": "Nenhum registro encontrado na tabela",
                "sInfo": "Mostrar _START_ até _END_ de _TOTAL_ registros",
                "sInfoEmpty": "Mostrar 0 até 0 de 0 registros",
                "sInfoFiltered": "(Filtrar de _MAX_ total registros)",
                "sInfoPostFix": "",
                "sInfoThousands": ".",
                "sLengthMenu": "Mostrar _MENU_ registros por página",
                "sLoadingRecords": "Carregando...",
                "sProcessing": "Processando...",
                "sZeroRecords": "Nenhum registro encontrado",
                "sSearch": "Pesquisar",
                "oPaginate": {
                    "sNext": "Próximo",
                    "sPrevious": "Anterior",
                    "sFirst": "Primeiro",
                    "sLast": "Último"
                },
                "oAria": {
                    "sSortAscending": ": Ordenar colunas de forma ascendente",
                    "sSortDescending": ": Ordenar colunas de forma descendente"
                }
            }
        });
    }

    const alertaSucesso = document.querySelector('.alert-success');
    if (alertaSucesso) {
        setTimeout(function () {
            fecharAlertaComEfeito(alertaSucesso);
        }, 2000); 
    }

    const alertaErro = document.querySelector('.alert-danger');
    if (alertaErro) {
        setTimeout(function () {
            fecharAlertaComEfeito(alertaErro);
        }, 5000); 
    }

    function fecharAlertaComEfeito(alerta) {
        if (alerta) {
            alerta.classList.remove('show');
            alerta.classList.add('fade');
            setTimeout(function () {
                alerta.remove();
            }, 300);
        }
    }

    const inputEmail = document.getElementById('input-email');
    const listaProvedores = document.getElementById('lista-provedores');

    if (inputEmail) {
       
        if (listaProvedores) {
            inputEmail.addEventListener('input', function () {
                if (this.value.indexOf('@') !== -1) {
                    listaProvedores.style.display = 'block';
                } else {
                    listaProvedores.style.display = 'none';
                }
            });

            
            document.addEventListener('click', function (e) {
                if (!e.target.closest('.group-email-container')) {
                    listaProvedores.style.display = 'none';
                }
            });

     
            const botoesProvedores = listaProvedores.getElementsByClassName('dropdown-item');
            for (let i = 0; i < botoesProvedores.length; i++) {
                botoesProvedores[i].addEventListener('click', function () {
                    const textoAtual = inputEmail.value.split('@')[0];
                    const provedor = this.getAttribute('data-value');

                    inputEmail.value = textoAtual + provedor;
                    listaProvedores.style.display = 'none';
                    inputEmail.focus();
                });
            }
        }

        
        inputEmail.addEventListener('blur', function () {
            const emailDigitado = this.value;
            const regraEmail = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|com\.br)$/;

            if (emailDigitado !== "") {
                if (!regraEmail.test(emailDigitado)) {
                    this.classList.add('is-invalid');
                    this.classList.remove('is-valid');
                } else {
                    this.classList.add('is-valid');
                    this.classList.remove('is-invalid');
                }
            }
        });

        
        inputEmail.addEventListener('input', function () {
            this.classList.remove('is-invalid');
        });
    }
});