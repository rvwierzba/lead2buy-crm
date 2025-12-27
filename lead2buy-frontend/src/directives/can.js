export default {
    mounted(el, binding) {
        const user = JSON.parse(localStorage.getItem('user') || '{}')

        if (!user.permissions || !user.permissions.includes(binding.value)) {
            el.style.display = 'none'
        }
    }
}
