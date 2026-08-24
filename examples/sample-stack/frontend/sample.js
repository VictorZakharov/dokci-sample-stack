fetch('/api/message')
  .then((response) => {
    if (!response.ok) {
      throw new Error('API returned ' + response.status);
    }

    return response.json();
  })
  .then((result) => {
    document.querySelector('#message').textContent = result.message;
  })
  .catch(() => {
    document.querySelector('#message').textContent = 'The sample API is unavailable.';
  });
