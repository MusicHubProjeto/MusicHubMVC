document.addEventListener(() => {
  // controle do menu lateral 
  const botaoToggle = document.getElementById('toggle-aside');
  const estadoSalvo = localStorage.getItem('musichub_admin_aside_fechado');

  if (estadoSalvo === 'true') {
    document.body.classList.add('aside-fechado');
  }

  if (botaoToggle) {
    botaoToggle.addEventListener('click', () => {
      const fechado = document.body.classList.toggle('aside-fechado');
      localStorage.setItem('musichub_admin_aside_fechado', fechado);
    });
  }

  // mostrar/ocultar campos demotivo e prazo 
  const selectStatus = document.getElementById('status-usuario');
  const blocoInativacao = document.getElementById('bloco-inativacao');

  if (selectStatus && blocoInativacao) {
    selectStatus.addEventListener('change', () => {
      blocoInativacao.style.display = selectStatus.value === 'inativo' ? 'block' : 'none';
    });
  }

  // feedback ao salvar edição 
  const formEditar = document.getElementById('form-editar-usuario');
  if (formEditar) {
    formEditar.addEventListener('submit', () => {
      const btnSalvar = formEditar.querySelector('.botao-salvar');
      if (btnSalvar) {
        btnSalvar.disabled = true;
        btnSalvar.textContent = 'Salvando...';
      }
    });
  }

  //  confirmação redefinir senha
  const btnRedefinir = document.getElementById('btn-redefinir-senha');
  const formRedefinir = document.getElementById('form-redefinir-senha');
  if (btnRedefinir && formRedefinir) {
    btnRedefinir.addEventListener('click', () => {
      if (confirm('Deseja enviar um link de redefinição de senha para este usuário?')) {
        formRedefinir.submit();
      }
    });
  }

  // confirmação antes de enviar o POST de exclusão 
  const formExcluir = document.getElementById('form-excluir-usuario');
  if (formExcluir) {
    formExcluir.addEventListener('submit', (evento) => {
      const confirmar = confirm('Tem certeza que deseja excluir este usuário permanentemente?');
      if (!confirmar) {
        evento.preventDefault();
      }
    });
  }
});