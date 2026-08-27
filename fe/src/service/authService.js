import api from './api';

export const login = async (email, password) => {
    const { data } = await api.post('/Auth/login', { email, password });
    const { accessToken, refreshToken } = data.value;
    localStorage.setItem('accessToken', accessToken);
    localStorage.setItem('refreshToken', refreshToken);
    return data.value;
};

export const logout = async () => {
    const refreshToken = localStorage.getItem('refreshToken');
    try {
        await api.post('/Auth/logout', { refreshToken });
    } finally {
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
    }
};

export const register = (data) => api.post('/Auth/register', data);
